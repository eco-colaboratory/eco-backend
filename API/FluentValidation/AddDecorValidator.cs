using Application.DTOs.Decor;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddDecorValidator : AbstractValidator<AddDecorRequest>
    {
        public AddDecorValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0.");
        }
    }
}
