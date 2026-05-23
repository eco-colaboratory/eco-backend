using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddFlowerTemplateValidator : AbstractValidator<AddFlowerTemplateRequest>
    {
        public AddFlowerTemplateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Constant.Validation.NameRequired);

            RuleFor(x => x.BasePrice)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.BasePriceGreaterThanOrEqualZero);
        }
    }
}
