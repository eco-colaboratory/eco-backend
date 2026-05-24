using Application.DTOs.Auth;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage(Constant.Validation.CurrentPasswordRequired);

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage(Constant.Validation.PasswordRequired)
                .MinimumLength(6).WithMessage(Constant.Validation.PasswordMinLength);

            RuleFor(x => x)
                .Must(x => x.CurrentPassword != x.NewPassword)
                .WithMessage(Constant.Validation.NewPasswordMustDifferFromCurrent);
        }
    }
}
