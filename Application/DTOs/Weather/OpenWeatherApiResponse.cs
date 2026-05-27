using System.Text.Json.Serialization;

namespace Application.DTOs.Weather
{
    public class OpenWeatherApiResponse
    {
        [JsonPropertyName("weather")]
        public List<OpenWeatherCondition>? Weather { get; set; }

        [JsonPropertyName("dt")]
        public long Dt { get; set; }

        [JsonPropertyName("sys")]
        public OpenWeatherSys? Sys { get; set; }

        [JsonPropertyName("rain")]
        public OpenWeatherPrecipitation? Rain { get; set; }

        [JsonPropertyName("snow")]
        public OpenWeatherPrecipitation? Snow { get; set; }
    }

    public class OpenWeatherCondition
    {
        [JsonPropertyName("main")]
        public string? Main { get; set; }

        [JsonPropertyName("icon")]
        public string? Icon { get; set; }
    }

    public class OpenWeatherSys
    {
        [JsonPropertyName("sunrise")]
        public long Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public long Sunset { get; set; }
    }

    public class OpenWeatherPrecipitation
    {
        [JsonPropertyName("1h")]
        public double OneHour { get; set; }

        [JsonPropertyName("3h")]
        public double ThreeHours { get; set; }
    }
}
