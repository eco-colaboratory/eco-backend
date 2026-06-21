using Application.Configuration;
using Application.Services;
using Application.Tests.Fakes;
using Application.Tests.TestSupport;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace Application.Tests
{
    // Covers Phase 2 success criteria — fixture-based, no live PayOS credentials required.
    // VerifyWebhookAsync runs through a real PayOSClient (local HMAC only, no network — see
    // FakePayOsGateway); CreatePaymentLinkAsync/GetPaymentLinkAsync are test-controlled stand-ins.
    public class PaymentServiceTests
    {
        private const string ChecksumKey = "test-checksum-key";

        private static (PaymentService Service, SqliteUnitOfWorkFactory Db, FakePayOsGateway Gateway) BuildService()
        {
            var db = new SqliteUnitOfWorkFactory();
            var gateway = new FakePayOsGateway(ChecksumKey);
            var settings = Options.Create(new PayOsSettings { ChecksumKey = ChecksumKey });
            var service = new PaymentService(db.UnitOfWork, gateway, settings, NullLogger<PaymentService>.Instance);
            return (service, db, gateway);
        }

        private static async Task<(User User, CoinPackage Package, PaymentOrder Order)> SeedOrderAsync(
            SqliteUnitOfWorkFactory db, PaymentOrderStatus status, DateTime expiresAt, long orderCode, int coinAmount = 500)
        {
            var user = new User("player@test.com", "player", "hash", "First", "Last") { Currency = 0 };
            var package = new CoinPackage { PriceVnd = 50000, CoinAmount = coinAmount };
            var order = new PaymentOrder
            {
                OrderCode = orderCode,
                UserId = user.Id,
                CoinPackageId = package.Id,
                AmountVnd = package.PriceVnd,
                Status = status,
                ExpiresAt = expiresAt,
            };

            await db.UnitOfWork.Users.AddAsync(user);
            await db.UnitOfWork.CoinPackages.AddAsync(package);
            await db.UnitOfWork.PaymentOrders.AddAsync(order);
            await db.UnitOfWork.CommitAsync();

            return (user, package, order);
        }

        private static Webhook BuildSignedWebhook(long orderCode, long amount, string checksumKey)
        {
            var data = new WebhookData
            {
                OrderCode = orderCode,
                Amount = amount,
                Description = "Topup",
                AccountNumber = "0123456789",
                Reference = "REF",
                TransactionDateTime = "2026-06-20 10:00:00",
                Currency = "VND",
                PaymentLinkId = "link-id",
                Code = "00",
                Description2 = "success",
            };
            return new Webhook
            {
                Code = "00",
                Description = "success",
                Success = true,
                Data = data,
                Signature = FakePayOsGateway.Sign(data, checksumKey),
            };
        }

        [Fact]
        public async Task HandleWebhookAsync_SameWebhookTwice_CreditsCoinOnlyOnce()
        {
            var harness = BuildService();
            using var dbScope = harness.Db;
            var (service, db, _) = harness;
            var (user, package, order) = await SeedOrderAsync(db, PaymentOrderStatus.Pending, DateTime.UtcNow.AddMinutes(15), orderCode: 1001);
            var webhook = BuildSignedWebhook(order.OrderCode, package.PriceVnd, ChecksumKey);

            var first = await service.HandleWebhookAsync(webhook);
            var second = await service.HandleWebhookAsync(webhook);

            Assert.NotNull(first.Success);
            Assert.NotNull(second.Success);

            var reloadedUser = await db.UnitOfWork.Users.GetByIdAsync(user.Id);
            var reloadedOrder = await db.UnitOfWork.PaymentOrders.GetByOrderCodeAsync(order.OrderCode);

            Assert.Equal(package.CoinAmount, reloadedUser!.Currency);
            Assert.Equal(PaymentOrderStatus.Paid, reloadedOrder!.Status);
        }

        [Fact]
        public async Task HandleWebhookAsync_AmountInPayloadDoesNotMatchPackage_CreditsPackageCoinAmountOnly()
        {
            var harness = BuildService();
            using var dbScope = harness.Db;
            var (service, db, _) = harness;
            var (user, package, order) = await SeedOrderAsync(db, PaymentOrderStatus.Pending, DateTime.UtcNow.AddMinutes(15), orderCode: 1002, coinAmount: 500);
            // Validly signed, but Data.Amount is nowhere near package.PriceVnd/CoinAmount.
            var webhook = BuildSignedWebhook(order.OrderCode, amount: 1, ChecksumKey);

            var result = await service.HandleWebhookAsync(webhook);
            Assert.NotNull(result.Success);

            var reloadedUser = await db.UnitOfWork.Users.GetByIdAsync(user.Id);
            Assert.Equal(package.CoinAmount, reloadedUser!.Currency);
        }

        [Fact]
        public async Task HandleWebhookAsync_InvalidSignature_NoDbWritesOccur()
        {
            var harness = BuildService();
            using var dbScope = harness.Db;
            var (service, db, _) = harness;
            var (user, package, order) = await SeedOrderAsync(db, PaymentOrderStatus.Pending, DateTime.UtcNow.AddMinutes(15), orderCode: 1003);
            var webhook = BuildSignedWebhook(order.OrderCode, package.PriceVnd, ChecksumKey);
            webhook.Signature = "tampered-signature";

            var result = await service.HandleWebhookAsync(webhook);

            Assert.Null(result.Success);
            Assert.NotNull(result.Error);
            Assert.Equal(401, result.Error!.Code);

            var reloadedUser = await db.UnitOfWork.Users.GetByIdAsync(user.Id);
            var reloadedOrder = await db.UnitOfWork.PaymentOrders.GetByOrderCodeAsync(order.OrderCode);
            Assert.Equal(0, reloadedUser!.Currency);
            Assert.Equal(PaymentOrderStatus.Pending, reloadedOrder!.Status);
        }

        [Fact]
        public async Task GetOrderStatusAsync_PastExpiry_ReportsExpiredNotPending()
        {
            var harness = BuildService();
            using var dbScope = harness.Db;
            var (service, db, gateway) = harness;
            var (user, _, order) = await SeedOrderAsync(db, PaymentOrderStatus.Pending, DateTime.UtcNow.AddMinutes(-1), orderCode: 1004);
            // Reconciliation will consult PayOS first (since Status == Pending) — simulate "still unpaid remotely".
            gateway.NextGetPaymentLinkResult = new PaymentLink { Status = PaymentLinkStatus.Pending };

            var result = await service.GetOrderStatusAsync(user.Id.ToString(), order.OrderCode);

            Assert.NotNull(result.Success);
            Assert.Equal(nameof(PaymentOrderStatus.Expired), result.Success!.Data.Status);
        }

        [Fact]
        public async Task HandleWebhookAsync_PaidWebhookForAlreadyExpiredOrder_StillCredits()
        {
            var harness = BuildService();
            using var dbScope = harness.Db;
            var (service, db, _) = harness;
            var (user, package, order) = await SeedOrderAsync(db, PaymentOrderStatus.Expired, DateTime.UtcNow.AddMinutes(-20), orderCode: 1005);
            var webhook = BuildSignedWebhook(order.OrderCode, package.PriceVnd, ChecksumKey);

            var result = await service.HandleWebhookAsync(webhook);
            Assert.NotNull(result.Success);

            var reloadedUser = await db.UnitOfWork.Users.GetByIdAsync(user.Id);
            var reloadedOrder = await db.UnitOfWork.PaymentOrders.GetByOrderCodeAsync(order.OrderCode);
            Assert.Equal(package.CoinAmount, reloadedUser!.Currency);
            Assert.Equal(PaymentOrderStatus.Paid, reloadedOrder!.Status);
        }
    }
}
