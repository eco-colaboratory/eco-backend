using Application.DTOs.DecoPlacement;
using FluentValidation;

namespace API.FluentValidation
{
    public class BatchMoveDecoRequestValidator : AbstractValidator<BatchMoveDecoRequest>
    {
        public BatchMoveDecoRequestValidator()
        {
            RuleFor(x => x.Moves)
                .NotNull().NotEmpty().WithMessage("Danh sách di chuyển không được để trống.");

            RuleForEach(x => x.Moves).ChildRules(entry =>
            {
                entry.RuleFor(e => e.Id).NotEmpty().WithMessage("Id không được để trống.");
                entry.RuleFor(e => e.X).Must(v => float.IsFinite(v)).WithMessage("X phải là số hợp lệ.");
                entry.RuleFor(e => e.Y).Must(v => float.IsFinite(v)).WithMessage("Y phải là số hợp lệ.");
            });
        }
    }
}
