using Application.DTOs.User;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AdminUpdateUserValidator : AbstractValidator<AdminUpdateUserRequest>
    {
        public AdminUpdateUserValidator()
        {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage(Constant.Validation.ValidEmailRequired)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.UserName)
                .MinimumLength(3).WithMessage(Constant.Validation.UsernameMinLength)
                .When(x => !string.IsNullOrWhiteSpace(x.UserName));

            RuleFor(x => x.Password)
                .MinimumLength(6).WithMessage(Constant.Validation.PasswordMinLength)
                .When(x => !string.IsNullOrWhiteSpace(x.Password));

            RuleFor(x => x.Currency)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.CurrencyGreaterThanOrEqualZero)
                .When(x => x.Currency.HasValue);

            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(1).WithMessage(Constant.Validation.LevelGreaterThanOrEqualOne)
                .When(x => x.Level.HasValue);
        }
    }
}
