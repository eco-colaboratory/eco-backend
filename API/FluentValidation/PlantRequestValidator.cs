using Application.DTOs.Garden;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class PlantRequestValidator : AbstractValidator<PlantRequest>
    {
        public PlantRequestValidator()
        {
            RuleFor(x => x.FlowerTemplateId)
                .NotEmpty().WithMessage(Constant.Validation.FlowerTemplateIdRequired)
                .Must(id => Guid.TryParse(id, out _))
                    .When(x => !string.IsNullOrEmpty(x.FlowerTemplateId))
                    .WithMessage(Constant.Error.InvalidFlowerTemplateId);
        }
    }
}
