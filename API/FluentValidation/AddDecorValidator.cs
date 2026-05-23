using Application.DTOs.Decor;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddDecorValidator : AbstractValidator<AddDecorRequest>
    {
        public AddDecorValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(Constant.Validation.NameRequired);

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.PriceGreaterThanOrEqualZero);
        }
    }
}
