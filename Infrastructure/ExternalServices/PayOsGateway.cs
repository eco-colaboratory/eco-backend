using Application.Interfaces;
using PayOS;
using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace Infrastructure.ExternalServices
{
    public class PayOsGateway : IPayOsGateway
    {
        private readonly PayOSClient _client;

        public PayOsGateway(PayOSClient client)
        {
            _client = client;
        }

        public Task<CreatePaymentLinkResponse> CreatePaymentLinkAsync(CreatePaymentLinkRequest request)
            => _client.PaymentRequests.CreateAsync(request);

        public Task<PaymentLink> GetPaymentLinkAsync(long orderCode)
            => _client.PaymentRequests.GetAsync(orderCode);

        public Task<WebhookData> VerifyWebhookAsync(Webhook webhook)
            => _client.Webhooks.VerifyAsync(webhook);
    }
}
