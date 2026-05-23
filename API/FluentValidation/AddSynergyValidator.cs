using Application.DTOs.Synergy;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddSynergyValidator : AbstractValidator<AddSynergyRequest>
    {
        public AddSynergyValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Constant.Validation.NameRequired);

            RuleFor(x => x.XpPlus)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.XpPlusGreaterThanOrEqualZero);

            RuleFor(x => x.CooldownMinus)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.CooldownMinusGreaterThanOrEqualZero);
        }
    }
}
