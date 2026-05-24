using Application.DTOs.User;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileRequest>
    {
        public UpdateProfileValidator()
        {
            RuleFor(x => x.FirstName)
                .MaximumLength(50).WithMessage(Constant.Validation.FirstNameMaxLength)
                .When(x => !string.IsNullOrWhiteSpace(x.FirstName));

            RuleFor(x => x.LastName)
                .MaximumLength(50).WithMessage(Constant.Validation.LastNameMaxLength)
                .When(x => !string.IsNullOrWhiteSpace(x.LastName));

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage(Constant.Validation.ValidEmailRequired)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.UserName)
                .MinimumLength(3).WithMessage(Constant.Validation.UsernameMinLength)
                .When(x => !string.IsNullOrWhiteSpace(x.UserName));
        }
    }
}
