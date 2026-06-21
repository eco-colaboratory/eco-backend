using Application.DTOs.Payment;
using Application.Helpers;
using Application.Interfaces;
using PayOS.Models.Webhooks;

namespace Application.Tests.Fakes
{
    // Hand-written stub for IPaymentService — no mocking library is referenced in this solution,
    // so controller tests drive behavior via these settable Next* fields instead.
    public class FakePaymentService : IPaymentService
    {
        public ApiResponse<List<CoinPackageDto>> NextGetPackagesResult { get; set; } =
            ApiResponse<List<CoinPackageDto>>.Create(new List<CoinPackageDto>());

        public (ApiResponse<CreateOrderResultDto>? Success, ApiError? Error) NextCreateOrderResult { get; set; } =
            (ApiResponse<CreateOrderResultDto>.Create(new CreateOrderResultDto()), null);

        public (ApiResponse<OrderStatusDto>? Success, ApiError? Error) NextGetOrderStatusResult { get; set; } =
            (ApiResponse<OrderStatusDto>.Create(new OrderStatusDto()), null);

        public (ApiResponse<bool>? Success, ApiError? Error) NextHandleWebhookResult { get; set; } =
            (ApiResponse<bool>.Create(true), null);

        // Captured call args, so tests can assert the controller forwarded the right values.
        public string? LastCreateOrderUserId { get; private set; }
        public Guid? LastCreateOrderPackageId { get; private set; }
        public string? LastGetOrderStatusUserId { get; private set; }
        public long? LastGetOrderStatusOrderCode { get; private set; }
        public Webhook? LastWebhookPayload { get; private set; }

        public Task<ApiResponse<List<CoinPackageDto>>> GetPackagesAsync()
        {
            return Task.FromResult(NextGetPackagesResult);
        }

        public Task<(ApiResponse<CreateOrderResultDto>? Success, ApiError? Error)> CreateOrderAsync(string userId, Guid packageId)
        {
            LastCreateOrderUserId = userId;
            LastCreateOrderPackageId = packageId;
            return Task.FromResult(NextCreateOrderResult);
        }

        public Task<(ApiResponse<OrderStatusDto>? Success, ApiError? Error)> GetOrderStatusAsync(string userId, long orderCode)
        {
            LastGetOrderStatusUserId = userId;
            LastGetOrderStatusOrderCode = orderCode;
            return Task.FromResult(NextGetOrderStatusResult);
        }

        public Task<(ApiResponse<bool>? Success, ApiError? Error)> HandleWebhookAsync(Webhook webhookPayload)
        {
            LastWebhookPayload = webhookPayload;
            return Task.FromResult(NextHandleWebhookResult);
        }

        public Task RunReconciliationSweepAsync()
        {
            return Task.CompletedTask;
        }
    }
}
