using Application.Interfaces;
using PayOS;
using PayOS.Crypto;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace Application.Tests.Fakes
{
    // VerifyWebhookAsync delegates to a real PayOSClient — confirmed via reflection probe that webhook
    // signature verification is pure local HMAC against ChecksumKey, no network call — so signature
    // tests exercise the actual SDK verification logic, not a hand-rolled reimplementation of it.
    // CreatePaymentLinkAsync/GetPaymentLinkAsync are fully test-controlled stand-ins for the two calls
    // that would otherwise hit the live PayOS API.
    public class FakePayOsGateway : IPayOsGateway
    {
        private readonly PayOSClient _realClient;

        public PaymentLink? NextGetPaymentLinkResult { get; set; }
        public CreatePaymentLinkResponse? NextCreatePaymentLinkResult { get; set; }

        public FakePayOsGateway(string checksumKey)
        {
            _realClient = new PayOSClient(new PayOSOptions
            {
                ClientId = "test-client",
                ApiKey = "test-api-key",
                ChecksumKey = checksumKey,
            });
        }

        public Task<CreatePaymentLinkResponse> CreatePaymentLinkAsync(CreatePaymentLinkRequest request)
            => Task.FromResult(NextCreatePaymentLinkResult ?? throw new InvalidOperationException("NextCreatePaymentLinkResult not set"));

        public Task<PaymentLink> GetPaymentLinkAsync(long orderCode)
            => Task.FromResult(NextGetPaymentLinkResult ?? throw new InvalidOperationException("NextGetPaymentLinkResult not set"));

        public Task<WebhookData> VerifyWebhookAsync(Webhook webhook)
            => _realClient.Webhooks.VerifyAsync(webhook);

        public static string Sign(WebhookData data, string checksumKey)
            => new CryptoProvider().CreateSignatureFromObject(data, checksumKey)!;
    }
}
