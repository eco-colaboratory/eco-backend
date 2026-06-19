using Application.DTOs.Payment;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayOS.Models.Webhooks;

namespace API.Controllers
{
    [ApiController]
    [Route("api")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("coin-packages")]
        [Authorize(Roles = Constant.Roles.Player)]
        [ProducesResponseType(typeof(ApiResponse<List<CoinPackageDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 401)]
        public async Task<IActionResult> GetCoinPackages()
        {
            var result = await _paymentService.GetPackagesAsync();
            return Ok(result);
        }

        [HttpPost("payments/orders")]
        [Authorize(Roles = Constant.Roles.Player)]
        [ProducesResponseType(typeof(ApiResponse<CreateOrderResultDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 502)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _paymentService.CreateOrderAsync(userId, request.PackageId);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpGet("payments/orders/{orderCode}/status")]
        [Authorize(Roles = Constant.Roles.Player)]
        [ProducesResponseType(typeof(ApiResponse<OrderStatusDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> GetOrderStatus(long orderCode)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _paymentService.GetOrderStatusAsync(userId, orderCode);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        // Public — called by PayOS's servers, not by an authenticated player. No [Authorize] on this
        // controller (matches AuthController's login/register convention), so no override is needed here.
        [HttpPost("payments/webhook")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        public async Task<IActionResult> HandleWebhook([FromBody] Webhook payload)
        {
            var (success, error) = await _paymentService.HandleWebhookAsync(payload);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
