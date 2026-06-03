namespace Application.DTOs.Garden
{
    public class PlotDto
    {
        public Guid PlotId { get; set; }
        public int PlotIndex { get; set; }
        public PlantedFlowerDto? PlantedFlower { get; set; }
    }
}
