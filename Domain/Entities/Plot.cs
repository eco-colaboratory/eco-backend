using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class Plot : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid GardenId { get; set; }
        public UserGarden Garden { get; set; } = null!;
        public int PlotIndex { get; set; }
        public Guid? PlantedFlowerId { get; set; }
        public PlantedFlower? PlantedFlower { get; set; }
    }
}