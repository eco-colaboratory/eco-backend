using Application.DTOs.Shop;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class ShopPurchaseRequestValidator : AbstractValidator<ShopPurchaseRequest>
    {
        public ShopPurchaseRequestValidator()
        {
            RuleFor(x => x.ItemId)
                .NotEmpty().WithMessage(Constant.Validation.MustSpecifyOneItemType);

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(1).WithMessage(Constant.Validation.QuantityMustBeAtLeastOne)
                .LessThanOrEqualTo(99).WithMessage(Constant.Validation.QuantityCannotExceedLimit);
        }
    }
}
