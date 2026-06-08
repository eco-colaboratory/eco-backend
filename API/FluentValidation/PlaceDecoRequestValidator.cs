using Application.DTOs.DecoPlacement;
using FluentValidation;

namespace API.FluentValidation
{
    public class PlaceDecoRequestValidator : AbstractValidator<PlaceDecoRequest>
    {
        private static readonly HashSet<string> ValidScenes = new(StringComparer.OrdinalIgnoreCase) { "garden", "school" };

        public PlaceDecoRequestValidator()
        {
            RuleFor(x => x.InventoryItemId)
                .NotEmpty().WithMessage("InventoryItemId không được để trống.");

            RuleFor(x => x.SceneName)
                .Must(s => ValidScenes.Contains(s ?? ""))
                .WithMessage("SceneName phải là 'garden' hoặc 'school'.");

            RuleFor(x => x.X)
                .Must(v => float.IsFinite(v)).WithMessage("X phải là số hợp lệ.");

            RuleFor(x => x.Y)
                .Must(v => float.IsFinite(v)).WithMessage("Y phải là số hợp lệ.");
        }
    }
}
