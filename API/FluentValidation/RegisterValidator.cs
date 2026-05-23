using Application.DTOs.Auth;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(Constant.Validation.FirstNameRequired)
                .MaximumLength(50).WithMessage(Constant.Validation.FirstNameMaxLength);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(Constant.Validation.LastNameRequired)
                .MaximumLength(50).WithMessage(Constant.Validation.LastNameMaxLength);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(Constant.Validation.PasswordRequired)
                .MinimumLength(6).WithMessage(Constant.Validation.PasswordMinLength);

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Email) || !string.IsNullOrWhiteSpace(x.Username))
                .WithMessage(Constant.Validation.EmailOrUsernameRequired);

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage(Constant.Validation.ValidEmailRequired)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Username)
                .MinimumLength(3).WithMessage(Constant.Validation.UsernameMinLength)
                .When(x => !string.IsNullOrWhiteSpace(x.Username));
        }
    }
}
