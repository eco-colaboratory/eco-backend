using Application.DTOs.Item;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddItemValidator : AbstractValidator<AddItemRequest>
    {
        public AddItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Constant.Validation.NameRequired);

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.PriceGreaterThanOrEqualZero);

            RuleFor(x => x.CooldownTime)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.CooldownTimeGreaterThanOrEqualZero);

            RuleFor(x => x.ReceivedExp)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.ReceivedExpGreaterThanOrEqualZero);

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage(Constant.Validation.InvalidItemType);
        }
    }
}
