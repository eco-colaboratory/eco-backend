using Application.DTOs.Decor;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateDecorValidator : AbstractValidator<UpdateDecorRequest>
    {
        public UpdateDecorValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Price.HasValue)
                .WithMessage(Constant.Validation.PriceGreaterThanOrEqualZero);
        }
    }
}
