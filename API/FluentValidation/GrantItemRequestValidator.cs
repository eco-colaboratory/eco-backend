using Application.DTOs.Shop;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class GrantItemRequestValidator : AbstractValidator<GrantItemRequest>
    {
        public GrantItemRequestValidator()
        {
            RuleFor(x => x.TargetUserId).NotEmpty().WithMessage(Constant.Error.InvalidUserId);

            RuleFor(x => x)
                .Must(x => x.ItemId.HasValue ^ x.FlowerTemplateId.HasValue)
                .WithMessage(Constant.Validation.MustSpecifyOneItemType);

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(1).WithMessage(Constant.Validation.QuantityMustBeAtLeastOne)
                .LessThanOrEqualTo(999).WithMessage(Constant.Validation.QuantityCannotExceedLimit);
        }
    }
}
