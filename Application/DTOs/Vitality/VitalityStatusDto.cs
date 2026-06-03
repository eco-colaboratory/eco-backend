using System;

namespace Application.DTOs.Vitality
{
    public class VitalityStatusDto
    {
        public bool IsReady { get; set; }
        public int SecondsUntilReady { get; set; }
        public DateTime? LastClaimUtc { get; set; }
    }
}
