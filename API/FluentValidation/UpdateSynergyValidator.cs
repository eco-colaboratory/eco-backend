using Application.DTOs.Synergy;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateSynergyValidator : AbstractValidator<UpdateSynergyRequest>
    {
        public UpdateSynergyValidator()
        {
            RuleFor(x => x.XpPlus)
                .GreaterThanOrEqualTo(0)
                .When(x => x.XpPlus.HasValue)
                .WithMessage(Constant.Validation.XpPlusGreaterThanOrEqualZero);

            RuleFor(x => x.CooldownMinus)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CooldownMinus.HasValue)
                .WithMessage(Constant.Validation.CooldownMinusGreaterThanOrEqualZero);
        }
    }
}
