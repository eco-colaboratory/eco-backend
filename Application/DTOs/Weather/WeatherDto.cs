namespace Application.DTOs.Weather
{
    public class WeatherDto
    {
        public bool IsDay { get; set; }
        public bool IsRaining { get; set; }
        public string Condition { get; set; } = "sunny";
        public long Sunrise { get; set; }
        public long Sunset { get; set; }
    }
}
