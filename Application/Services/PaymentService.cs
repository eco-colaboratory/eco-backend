using Application.Configuration;
using Application.DTOs.Payment;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        // PayOS GET payment-link-status calls are capped to roughly one per order per this window,
        // regardless of how often a client polls GetOrderStatusAsync or how often the sweep runs.
        private static readonly TimeSpan ReconciliationRateLimit = TimeSpan.FromSeconds(30);

        // Orders that recently expired are still worth reconciling — PayOS may have charged the
        // player right as the 15-minute window closed.
        private static readonly TimeSpan RecentExpiryGrace = TimeSpan.FromMinutes(3);

        private readonly IUnitOfWork _unitOfWork;
        private readonly IPayOsGateway _payOsGateway;
        private readonly PayOsSettings _payOsSettings;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IUnitOfWork unitOfWork,
            IPayOsGateway payOsGateway,
            IOptions<PayOsSettings> payOsSettings,
            ILogger<PaymentService> logger)
        {
            _unitOfWork    = unitOfWork;
            _payOsGateway  = payOsGateway;
            _payOsSettings = payOsSettings.Value;
            _logger        = logger;
        }

        public async Task<ApiResponse<List<CoinPackageDto>>> GetPackagesAsync()
        {
            var packages = await _unitOfWork.CoinPackages.GetActiveAsync();
            var dtos = packages.Select(p => new CoinPackageDto
            {
                Id         = p.Id.ToString(),
                PriceVnd   = p.PriceVnd,
                CoinAmount = p.CoinAmount,
            }).ToList();

            return ApiResponse<List<CoinPackageDto>>.Create(dtos, Constant.Success.CoinPackagesRetrieved);
        }

        public async Task<(ApiResponse<CreateOrderResultDto>? Success, ApiError? Error)> CreateOrderAsync(string userId, Guid packageId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var package = await _unitOfWork.CoinPackages.GetByIdAsync(packageId);
            if (package == null)
                return (null, ApiError.Create(404, Constant.Error.CoinPackageNotFound));
            if (!package.IsActive)
                return (null, ApiError.Create(400, Constant.Error.CoinPackageInactive));

            const int maxAttempts = 2;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var orderCode = GenerateOrderCode();

                CreatePaymentLinkResponse payOsResponse;
                try
                {
                    payOsResponse = await _payOsGateway.CreatePaymentLinkAsync(new CreatePaymentLinkRequest
                    {
                        OrderCode   = orderCode,
                        Amount      = package.PriceVnd,
                        Description = $"Topup {package.CoinAmount} coin",
                        ReturnUrl   = _payOsSettings.ReturnUrl,
                        CancelUrl   = _payOsSettings.CancelUrl,
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "PayOS createPaymentLink failed for packageId={PackageId} userId={UserId}", packageId, userGuid);
                    return (null, ApiError.Create(502, Constant.Error.FailedToCreatePaymentOrder));
                }

                var order = new PaymentOrder
                {
                    OrderCode     = orderCode,
                    UserId        = userGuid,
                    CoinPackageId = package.Id,
                    AmountVnd     = package.PriceVnd,
                    Status        = PaymentOrderStatus.Pending,
                    ExpiresAt     = DateTime.UtcNow.AddMinutes(15),
                };

                try
                {
                    await _unitOfWork.PaymentOrders.AddAsync(order);
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex) when (attempt < maxAttempts)
                {
                    // The only realistic write failure here is a colliding OrderCode unique-index hit
                    // (package/user FKs were already validated above) — regenerate and retry. The
                    // already-created PayOS link for this attempt is abandoned; see plan.md Risks (LOW).
                    _logger.LogWarning(ex, "PaymentOrder insert failed on attempt {Attempt}, retrying with a new OrderCode", attempt);
                    continue;
                }

                return (ApiResponse<CreateOrderResultDto>.Create(new CreateOrderResultDto
                {
                    OrderCode     = orderCode,
                    CheckoutUrl   = payOsResponse.CheckoutUrl,
                    ExpiresAtUnix = new DateTimeOffset(order.ExpiresAt, TimeSpan.Zero).ToUnixTimeSeconds(),
                }, Constant.Success.PaymentOrderCreated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToCreatePaymentOrder));
        }

        public async Task<(ApiResponse<OrderStatusDto>? Success, ApiError? Error)> GetOrderStatusAsync(string userId, long orderCode)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var order = await _unitOfWork.PaymentOrders.GetByOrderCodeAsync(orderCode);
            if (order == null || order.UserId != userGuid)
                return (null, ApiError.Create(404, Constant.Error.PaymentOrderNotFound));

            var now = DateTime.UtcNow;
            if (IsEligibleForReconciliation(order, now))
            {
                await ReconcileOrderAsync(order, now);
                order = await _unitOfWork.PaymentOrders.GetByOrderCodeAsync(orderCode) ?? order;
            }

            if (order.Status == PaymentOrderStatus.Pending && now >= order.ExpiresAt)
            {
                await _unitOfWork.PaymentOrders.MarkExpiredPastDueAsync(now);
                order = await _unitOfWork.PaymentOrders.GetByOrderCodeAsync(orderCode) ?? order;
            }

            int? currentCurrency = null;
            if (order.Status == PaymentOrderStatus.Paid)
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
                currentCurrency = user?.Currency;
            }

            return (ApiResponse<OrderStatusDto>.Create(new OrderStatusDto
            {
                OrderCode       = order.OrderCode,
                Status          = order.Status.ToString(),
                CurrentCurrency = currentCurrency,
            }, Constant.Success.PaymentStatusRetrieved), null);
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> HandleWebhookAsync(Webhook webhookPayload)
        {
            WebhookData verified;
            try
            {
                verified = await _payOsGateway.VerifyWebhookAsync(webhookPayload);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "PayOS webhook signature verification failed for orderCode={OrderCode}",
                    webhookPayload?.Data?.OrderCode);
                return (null, ApiError.Create(401, Constant.Error.InvalidWebhookSignature));
            }

            _logger.LogInformation(
                "PayOS webhook verified: orderCode={OrderCode} code={Code} success={Success} desc={Description}",
                verified.OrderCode, webhookPayload.Code, webhookPayload.Success, webhookPayload.Description);

            if (webhookPayload.Success && webhookPayload.Code == "00")
            {
                await ApplyPaidCreditAsync(verified.OrderCode, "webhook");
            }
            else
            {
                await _unitOfWork.PaymentOrders.TryTransitionToCancelledAsync(verified.OrderCode);
            }

            return (ApiResponse<bool>.Create(true), null);
        }

        public async Task RunReconciliationSweepAsync()
        {
            var now = DateTime.UtcNow;
            var candidates = await _unitOfWork.PaymentOrders.GetReconciliationCandidatesAsync(now.Subtract(RecentExpiryGrace));

            foreach (var order in candidates)
            {
                try
                {
                    await ReconcileOrderAsync(order, DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Reconciliation sweep failed for orderCode={OrderCode}", order.OrderCode);
                }
            }

            await _unitOfWork.PaymentOrders.MarkExpiredPastDueAsync(DateTime.UtcNow);
        }

        private static bool IsEligibleForReconciliation(PaymentOrder order, DateTime now)
            => order.Status == PaymentOrderStatus.Pending
                || (order.Status == PaymentOrderStatus.Expired && order.ExpiresAt >= now.Subtract(RecentExpiryGrace));

        // Shared by the lazy poll path (GetOrderStatusAsync) and the background sweep — rate-limited
        // via LastReconciliationAt so neither path can exceed one PayOS call per order per 30s combined.
        private async Task ReconcileOrderAsync(PaymentOrder order, DateTime now)
        {
            var rateLimitCutoff = now.Subtract(ReconciliationRateLimit);
            if (order.LastReconciliationAt.HasValue && order.LastReconciliationAt.Value > rateLimitCutoff)
                return;

            var claimed = await _unitOfWork.PaymentOrders.TryClaimReconciliationAsync(order.OrderCode, now, rateLimitCutoff);
            if (claimed == 0)
                return; // another in-flight check already claimed this order's reconciliation window

            PaymentLink remote;
            try
            {
                remote = await _payOsGateway.GetPaymentLinkAsync(order.OrderCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Reconciliation: PayOS GET payment-link-status failed for orderCode={OrderCode}", order.OrderCode);
                return;
            }

            switch (remote.Status)
            {
                case PaymentLinkStatus.Paid:
                    await ApplyPaidCreditAsync(order.OrderCode, "reconciliation");
                    break;
                case PaymentLinkStatus.Cancelled:
                    await _unitOfWork.PaymentOrders.TryTransitionToCancelledAsync(order.OrderCode);
                    break;
                default:
                    if (now >= order.ExpiresAt)
                        await _unitOfWork.PaymentOrders.MarkExpiredPastDueAsync(now);
                    break;
            }
        }

        // Idempotent credit path shared by the webhook handler and the reconciliation check. Guard is
        // Pending OR Expired (not Pending alone) — see plan.md step 6 for why a late-but-valid PAID
        // event must still credit an order the expiry sweep already flipped to Expired. The credited
        // amount always comes from CoinPackage.CoinAmount resolved server-side, never from caller input.
        private async Task<bool> ApplyPaidCreditAsync(long orderCode, string source)
        {
            var now = DateTime.UtcNow;
            await _unitOfWork.BeginTransactionAsync();

            var rows = await _unitOfWork.PaymentOrders.TryTransitionToPaidAsync(orderCode, now);
            if (rows == 0)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogInformation("Payment credit skipped (already processed or not eligible): orderCode={OrderCode} source={Source}", orderCode, source);
                return false;
            }

            var order = await _unitOfWork.PaymentOrders.GetByOrderCodeAsync(orderCode);
            var package = order != null ? await _unitOfWork.CoinPackages.GetByIdAsync(order.CoinPackageId) : null;
            var user = order != null ? await _unitOfWork.Users.GetByIdAsync(order.UserId) : null;

            if (order == null || package == null || user == null)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError("Payment credit inconsistency: orderCode={OrderCode} order/package/user missing after Paid transition", orderCode);
                return false;
            }

            user.Currency += package.CoinAmount;
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Payment credited: orderCode={OrderCode} userId={UserId} coinAmount={CoinAmount} source={Source}",
                orderCode, user.Id, package.CoinAmount, source);
            return true;
        }

        private static long GenerateOrderCode()
        {
            var ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var suffix = Random.Shared.Next(100, 999);
            return ms * 1000 + suffix;
        }
    }
}
