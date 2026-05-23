using Application.DTOs.Item;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateItemValidator : AbstractValidator<UpdateItemRequest>
    {
        public UpdateItemValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Price.HasValue)
                .WithMessage(Constant.Validation.PriceGreaterThanOrEqualZero);

            RuleFor(x => x.CooldownTime)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CooldownTime.HasValue)
                .WithMessage(Constant.Validation.CooldownTimeGreaterThanOrEqualZero);

            RuleFor(x => x.ReceivedExp)
                .GreaterThanOrEqualTo(0)
                .When(x => x.ReceivedExp.HasValue)
                .WithMessage(Constant.Validation.ReceivedExpGreaterThanOrEqualZero);

            RuleFor(x => x.Type)
                .IsInEnum()
                .When(x => x.Type.HasValue)
                .WithMessage(Constant.Validation.InvalidItemType);
        }
    }
}
