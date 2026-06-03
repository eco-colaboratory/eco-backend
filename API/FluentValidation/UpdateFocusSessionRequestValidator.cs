using Application.DTOs.FocusSession;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateFocusSessionRequestValidator : AbstractValidator<UpdateFocusSessionRequest>
    {
        public UpdateFocusSessionRequestValidator()
        {
            RuleFor(x => x.Strikes).GreaterThanOrEqualTo(0).LessThanOrEqualTo(3);
        }
    }
}
