using Application.DTOs.Auth;
using FluentValidation;

namespace API.FluentValidation
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    { 
        public LoginValidator() 
        {
            RuleFor(x => x.Account)
                .NotEmpty().WithMessage("Email or UserName is required.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
