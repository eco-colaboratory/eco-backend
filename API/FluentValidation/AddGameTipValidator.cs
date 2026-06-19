using Application.DTOs.GameTip;
using FluentValidation;

namespace API.FluentValidation
{
    public class AddGameTipValidator : AbstractValidator<AddGameTipRequest>
    {
        public AddGameTipValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.")
                .MaximumLength(3000).WithMessage("Content must not exceed 3000 characters.");

            RuleFor(x => x.SortOrder)
                .GreaterThanOrEqualTo(0).WithMessage("SortOrder must be greater than or equal to 0.");
        }
    }
}
