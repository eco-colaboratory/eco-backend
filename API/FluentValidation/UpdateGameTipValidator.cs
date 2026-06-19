using Application.DTOs.GameTip;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateGameTipValidator : AbstractValidator<UpdateGameTipRequest>
    {
        public UpdateGameTipValidator()
        {
            RuleFor(x => x.Title)
                .MaximumLength(100).WithMessage("Title must not exceed 100 characters.")
                .When(x => !string.IsNullOrEmpty(x.Title));

            RuleFor(x => x.Content)
                .MaximumLength(3000).WithMessage("Content must not exceed 3000 characters.")
                .When(x => !string.IsNullOrEmpty(x.Content));

            RuleFor(x => x.SortOrder)
                .GreaterThanOrEqualTo(0).WithMessage("SortOrder must be greater than or equal to 0.")
                .When(x => x.SortOrder.HasValue);
        }
    }
}
