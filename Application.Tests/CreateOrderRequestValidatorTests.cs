using API.FluentValidation;
using Application.DTOs.Payment;

namespace Application.Tests
{
    public class CreateOrderRequestValidatorTests
    {
        private readonly CreateOrderRequestValidator _validator = new();

        [Fact]
        public void Validate_PackageIdIsEmpty_IsInvalid()
        {
            var request = new CreateOrderRequest { PackageId = Guid.Empty };

            var result = _validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateOrderRequest.PackageId));
        }

        [Fact]
        public void Validate_PackageIdIsNonEmptyGuid_IsValid()
        {
            var request = new CreateOrderRequest { PackageId = Guid.NewGuid() };

            var result = _validator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}
