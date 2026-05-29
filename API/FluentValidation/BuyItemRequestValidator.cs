using Application.DTOs.Shop;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class BuyItemRequestValidator : AbstractValidator<BuyItemRequest>
    {
        public BuyItemRequestValidator()
        {
            RuleFor(x => x)
                .Must(x => x.ItemId.HasValue ^ x.FlowerTemplateId.HasValue)
                .WithMessage(Constant.Validation.MustSpecifyOneItemType);

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(1).WithMessage(Constant.Validation.QuantityMustBeAtLeastOne)
                .LessThanOrEqualTo(99).WithMessage(Constant.Validation.QuantityCannotExceedLimit);
        }
    }
}
