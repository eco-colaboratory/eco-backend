using Application.DTOs.Synergy;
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
                .WithMessage("XpPlus must be greater than or equal to 0.");

            RuleFor(x => x.CooldownMinus)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CooldownMinus.HasValue)
                .WithMessage("CooldownMinus must be greater than or equal to 0.");
        }
    }
}
