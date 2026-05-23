using Application.DTOs.Auth;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Account)
                .NotEmpty().WithMessage(Constant.Validation.AccountRequired);
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(Constant.Validation.PasswordRequired);
        }
    }
}
