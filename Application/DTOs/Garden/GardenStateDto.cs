namespace Application.DTOs.Garden
{
    public class GardenStateDto
    {
        public Guid GardenId { get; set; }
        public string GardenName { get; set; } = string.Empty;
        public List<PlotDto> Plots { get; set; } = new();
    }
}
