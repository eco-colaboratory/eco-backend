using Application.DTOs.Decor;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateDecorValidator : AbstractValidator<UpdateDecorRequest>
    {
        public UpdateDecorValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Price.HasValue)
                .WithMessage("Price must be greater than or equal to 0.");
        }
    }
}
