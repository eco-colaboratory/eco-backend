namespace Application.DTOs.Garden
{
    public class PlantRequest
    {
        // Kept as string to allow Guid validation in FluentValidation before parsing
        public string FlowerTemplateId { get; set; } = string.Empty;
    }
}
