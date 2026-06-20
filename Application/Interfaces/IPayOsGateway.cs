using PayOS.Models.V2.PaymentRequests;
using PayOS.Models.Webhooks;

namespace Application.Interfaces
{
    // Thin seam around PayOSClient's non-virtual, non-mockable sub-clients (PaymentRequests, Webhooks)
    // so PaymentService can be unit tested with a fake instead of hitting the real PayOS API.
    public interface IPayOsGateway
    {
        Task<CreatePaymentLinkResponse> CreatePaymentLinkAsync(CreatePaymentLinkRequest request);
        Task<PaymentLink> GetPaymentLinkAsync(long orderCode);
        Task<WebhookData> VerifyWebhookAsync(Webhook webhook);
    }
}
