using Application.DTOs.ApiConfig;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddApiConfigValidator : AbstractValidator<AddApiConfigRequest>
    {
        public AddApiConfigValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Constant.Validation.NameRequired);

            RuleFor(x => x.BaseUrl)
                .NotEmpty().WithMessage(Constant.Validation.BaseUrlRequired);

            RuleFor(x => x.ApiKey)
                .NotEmpty().WithMessage(Constant.Validation.ApiKeyRequired);

            RuleFor(x => x.RefreshInterval)
                .GreaterThan(0).WithMessage(Constant.Validation.RefreshIntervalGreaterThanZero);
        }
    }
}
