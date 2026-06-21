namespace Application.DTOs.Garden
{
    public class DigUpRewardDto
    {
        public Guid PlotId { get; set; }
        public Guid ClearedFlowerTemplateId { get; set; }
        public int NewSeedQuantity { get; set; }
    }
}
