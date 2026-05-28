namespace Application.DTOs.Garden
{
    public class PlantedFlowerDto
    {
        public Guid Id { get; set; }
        public Guid FlowerTemplateId { get; set; }
        public int CurrentXp { get; set; }
        public DateTime? LastWateredAt { get; set; }
        public DateTime? LastFertilizedAt { get; set; }
        public DateTime? LastPesticideAt { get; set; }
        public DateTime PlantedAt { get; set; }
    }
}
