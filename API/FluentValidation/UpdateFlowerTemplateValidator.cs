using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateFlowerTemplateValidator : AbstractValidator<UpdateFlowerTemplateRequest>
    {
        public UpdateFlowerTemplateValidator()
        {
            RuleFor(x => x.BasePrice)
                .GreaterThanOrEqualTo(0).When(x => x.BasePrice.HasValue).WithMessage(Constant.Validation.BasePriceGreaterThanOrEqualZero);
        }
    }
}
