using Application.DTOs.Item;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddItemValidator : AbstractValidator<AddItemRequest>
    {
        public AddItemValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0.");

            RuleFor(x => x.CooldownTime)
                .GreaterThanOrEqualTo(0).WithMessage("CooldownTime must be greater than or equal to 0.");

            RuleFor(x => x.ReceivedExp)
                .GreaterThanOrEqualTo(0).WithMessage("ReceivedExp must be greater than or equal to 0.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid ItemType.");
        }
    }
}