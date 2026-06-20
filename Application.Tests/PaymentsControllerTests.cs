using System.Security.Claims;
using API.Controllers;
using Application.DTOs.Payment;
using Application.Helpers;
using Application.Tests.Fakes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PayOS.Models.Webhooks;

namespace Application.Tests
{
    // Covers Phase 3 success criterion ("controller-level tests") for PaymentsController.
    // Exercises the controller directly against a hand-written fake IPaymentService — no
    // mocking library or WebApplicationFactory-style HTTP harness exists in this project yet,
    // so this follows the simple unit-style controller test pattern instead.
    public class PaymentsControllerTests
    {
        private static PaymentsController BuildController(FakePaymentService service, string? userId)
        {
            var controller = new PaymentsController(service);

            var claims = new List<Claim>();
            if (userId != null)
                claims.Add(new Claim("id", userId));

            var identity = new ClaimsIdentity(claims, userId != null ? "TestAuth" : null);
            var principal = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal },
            };

            return controller;
        }

        [Fact]
        public async Task CreateOrder_ServiceSucceeds_Returns200WithSuccessDto()
        {
            var service = new FakePaymentService();
            var successDto = new CreateOrderResultDto
            {
                OrderCode = 12345,
                CheckoutUrl = "https://pay.payos.vn/checkout/12345",
                ExpiresAtUnix = 1750000000,
            };
            service.NextCreateOrderResult = (ApiResponse<CreateOrderResultDto>.Create(successDto), null);
            var controller = BuildController(service, userId: Guid.NewGuid().ToString());

            var packageId = Guid.NewGuid();
            var result = await controller.CreateOrder(new CreateOrderRequest { PackageId = packageId });

            var okResult = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponse<CreateOrderResultDto>>(okResult.Value);
            Assert.True(body.IsSuccess);
            Assert.Equal(successDto.OrderCode, body.Data.OrderCode);
            Assert.Equal(successDto.CheckoutUrl, body.Data.CheckoutUrl);
            Assert.Equal(packageId, service.LastCreateOrderPackageId);
        }

        [Fact]
        public async Task CreateOrder_ServiceReturnsNotFoundError_Returns404NotDefault400()
        {
            var service = new FakePaymentService();
            var notFoundError = ApiError.Create(404, "Package not found.");
            service.NextCreateOrderResult = (null, notFoundError);
            var controller = BuildController(service, userId: Guid.NewGuid().ToString());

            var result = await controller.CreateOrder(new CreateOrderRequest { PackageId = Guid.NewGuid() });

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(404, statusResult.StatusCode);
            var error = Assert.IsType<ApiError>(statusResult.Value);
            Assert.Equal(404, error.Code);
        }

        [Fact]
        public async Task CreateOrder_ServiceReturnsBadGatewayError_Returns502()
        {
            var service = new FakePaymentService();
            service.NextCreateOrderResult = (null, ApiError.Create(502, "PayOS unreachable."));
            var controller = BuildController(service, userId: Guid.NewGuid().ToString());

            var result = await controller.CreateOrder(new CreateOrderRequest { PackageId = Guid.NewGuid() });

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(502, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetCoinPackages_NoIdClaim_Returns200SinceActionHasNoGuardOfItsOwn()
        {
            // GetCoinPackages has no manual userId guard in the controller (unlike the other 3
            // actions) — it relies entirely on [Authorize]. Calling it directly (bypassing the
            // auth pipeline, as these unit tests do) always reaches the service.
            var service = new FakePaymentService();
            var packages = new List<CoinPackageDto> { new() { Id = "p1", PriceVnd = 10000, CoinAmount = 100 } };
            service.NextGetPackagesResult = ApiResponse<List<CoinPackageDto>>.Create(packages);
            var controller = BuildController(service, userId: null);

            var result = await controller.GetCoinPackages();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponse<List<CoinPackageDto>>>(okResult.Value);
            Assert.Single(body.Data);
        }

        [Fact]
        public async Task CreateOrder_NoIdClaim_Returns401Unauthorized()
        {
            var service = new FakePaymentService();
            var controller = BuildController(service, userId: null);

            var result = await controller.CreateOrder(new CreateOrderRequest { PackageId = Guid.NewGuid() });

            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var error = Assert.IsType<ApiError>(unauthorizedResult.Value);
            Assert.Equal(401, error.Code);
            // Service must never be reached when the id claim is missing.
            Assert.Null(service.LastCreateOrderUserId);
        }

        [Fact]
        public async Task GetOrderStatus_NoIdClaim_Returns401Unauthorized()
        {
            var service = new FakePaymentService();
            var controller = BuildController(service, userId: null);

            var result = await controller.GetOrderStatus(orderCode: 999);

            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var error = Assert.IsType<ApiError>(unauthorizedResult.Value);
            Assert.Equal(401, error.Code);
            Assert.Null(service.LastGetOrderStatusUserId);
        }

        [Fact]
        public async Task GetOrderStatus_WithIdClaim_ForwardsUserIdAndOrderCodeToService()
        {
            var service = new FakePaymentService();
            var statusDto = new OrderStatusDto { OrderCode = 555, Status = "Paid", CurrentCurrency = 1000 };
            service.NextGetOrderStatusResult = (ApiResponse<OrderStatusDto>.Create(statusDto), null);
            var userId = Guid.NewGuid().ToString();
            var controller = BuildController(service, userId);

            var result = await controller.GetOrderStatus(orderCode: 555);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponse<OrderStatusDto>>(okResult.Value);
            Assert.Equal("Paid", body.Data.Status);
            Assert.Equal(userId, service.LastGetOrderStatusUserId);
            Assert.Equal(555, service.LastGetOrderStatusOrderCode);
        }

        [Fact]
        public async Task HandleWebhook_NoUserOrAuthContextAtAll_Returns200()
        {
            // HandleWebhook has no [Authorize] and no manual userId guard — it must be reachable
            // with zero auth context, exactly as PayOS's own servers will call it.
            var service = new FakePaymentService();
            service.NextHandleWebhookResult = (ApiResponse<bool>.Create(true), null);
            var controller = new PaymentsController(service);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext(), // default (unauthenticated, no User claims set)
            };

            var payload = new Webhook { Code = "00", Description = "success", Success = true, Signature = "sig" };
            var result = await controller.HandleWebhook(payload);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponse<bool>>(okResult.Value);
            Assert.True(body.IsSuccess);
            Assert.True(body.Data);
            Assert.Same(payload, service.LastWebhookPayload);
        }

        [Fact]
        public async Task HandleWebhook_ServiceReturnsError_ReturnsServiceErrorCode()
        {
            var service = new FakePaymentService();
            service.NextHandleWebhookResult = (null, ApiError.Create(401, "Invalid signature."));
            var controller = new PaymentsController(service);
            controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };

            var result = await controller.HandleWebhook(new Webhook { Signature = "bad" });

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(401, statusResult.StatusCode);
        }
    }
}
