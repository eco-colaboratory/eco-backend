using Application.DTOs.Garden;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class CareRequestValidator : AbstractValidator<CareRequest>
    {
        public CareRequestValidator()
        {
            RuleFor(x => x.Action)
                .IsInEnum().WithMessage(Constant.Validation.InvalidCareActionValue);
        }
    }
}
