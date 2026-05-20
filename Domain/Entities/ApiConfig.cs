using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class ApiConfig : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int RefreshInterval { get; set; } // in minutes
        public DateTime? LastSyncedAt { get; set; }
    }
}