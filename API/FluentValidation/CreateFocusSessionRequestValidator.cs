using Application.DTOs.FocusSession;
using FluentValidation;

namespace API.FluentValidation
{
    public class CreateFocusSessionRequestValidator : AbstractValidator<CreateFocusSessionRequest>
    {
        public CreateFocusSessionRequestValidator()
        {
            RuleFor(x => x.TargetDuration).GreaterThanOrEqualTo(1).LessThanOrEqualTo(480);
        }
    }
}
