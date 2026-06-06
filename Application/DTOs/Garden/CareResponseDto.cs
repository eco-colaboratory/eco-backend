namespace Application.DTOs.Garden
{
    public class CareResponseDto
    {
        public PlotDto UpdatedPlot { get; set; } = null!;
        public Guid ConsumedItemId { get; set; }
        public int RemainingQuantity { get; set; }
        public int? NewUserXP { get; set; }
        public int? NewUserLevel { get; set; }
    }
}
