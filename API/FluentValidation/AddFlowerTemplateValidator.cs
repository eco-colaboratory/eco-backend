using Application.DTOs.FlowerTemplate;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddFlowerTemplateValidator : AbstractValidator<AddFlowerTemplateRequest>
    {
        public AddFlowerTemplateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.BasePrice)
                .GreaterThanOrEqualTo(0).WithMessage("BasePrice must be greater than or equal to 0.");
        }
    }
}
