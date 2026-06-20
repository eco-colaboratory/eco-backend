using Application.DTOs.Payment;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.PackageId)
                .NotEqual(Guid.Empty).WithMessage(Constant.Validation.PackageIdRequired);
        }
    }
}
