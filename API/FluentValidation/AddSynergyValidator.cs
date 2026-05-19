using Application.DTOs.Synergy;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddSynergyValidator : AbstractValidator<AddSynergyRequest>
    {
        public AddSynergyValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.XpPlus)
                .GreaterThanOrEqualTo(0).WithMessage("XpPlus must be greater than or equal to 0.");

            RuleFor(x => x.CooldownMinus)
                .GreaterThanOrEqualTo(0).WithMessage("CooldownMinus must be greater than or equal to 0.");
        }
    }
}
