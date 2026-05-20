using Application.DTOs.Item;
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
                .WithMessage("Price must be greater than or equal to 0.");

            RuleFor(x => x.CooldownTime)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CooldownTime.HasValue)
                .WithMessage("CooldownTime must be greater than or equal to 0.");

            RuleFor(x => x.ReceivedExp)
                .GreaterThanOrEqualTo(0)
                .When(x => x.ReceivedExp.HasValue)
                .WithMessage("ReceivedExp must be greater than or equal to 0.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .When(x => x.Type.HasValue)
                .WithMessage("Invalid ItemType.");
        }
    }
}