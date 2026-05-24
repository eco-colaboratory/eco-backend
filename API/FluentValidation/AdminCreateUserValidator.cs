using Application.DTOs.User;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AdminCreateUserValidator : AbstractValidator<AdminCreateUserRequest>
    {
        public AdminCreateUserValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(Constant.Validation.FirstNameRequired);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(Constant.Validation.LastNameRequired);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(Constant.Validation.PasswordRequired)
                .MinimumLength(6).WithMessage(Constant.Validation.PasswordMinLength);

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Email) || !string.IsNullOrWhiteSpace(x.UserName))
                .WithMessage(Constant.Validation.EmailOrUsernameRequired);

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage(Constant.Validation.ValidEmailRequired)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.UserName)
                .MinimumLength(3).WithMessage(Constant.Validation.UsernameMinLength)
                .When(x => !string.IsNullOrWhiteSpace(x.UserName));

            RuleFor(x => x.Currency)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.CurrencyGreaterThanOrEqualZero)
                .When(x => x.Currency.HasValue);

            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(1).WithMessage(Constant.Validation.LevelGreaterThanOrEqualOne)
                .When(x => x.Level.HasValue);
        }
    }
}
