using Application.DTOs.Payment;
using Application.Helpers;
using PayOS.Models.Webhooks;

namespace Application.Interfaces
{
    public interface IPaymentService
    {
        Task<ApiResponse<List<CoinPackageDto>>> GetPackagesAsync();
        Task<(ApiResponse<CreateOrderResultDto>? Success, ApiError? Error)> CreateOrderAsync(string userId, Guid packageId);
        Task<(ApiResponse<OrderStatusDto>? Success, ApiError? Error)> GetOrderStatusAsync(string userId, long orderCode);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> HandleWebhookAsync(Webhook webhookPayload);

        /// <summary>Used by the background reconciliation sweep — reconciles every eligible order in one pass.</summary>
        Task RunReconciliationSweepAsync();
    }
}
