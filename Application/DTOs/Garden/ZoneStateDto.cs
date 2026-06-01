namespace Application.DTOs.Garden
{
    public class ZoneStateDto
    {
        public string ZoneId { get; set; } = string.Empty;
        public bool IsUnlocked { get; set; }
        public int RequiredLevel { get; set; }
        public List<string> PlotIds { get; set; } = new();
    }
}
