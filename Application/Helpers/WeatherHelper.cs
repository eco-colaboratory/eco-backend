using Application.DTOs.Weather;

namespace Application.Helpers
{
    public static class WeatherHelper
    {
        private static readonly HashSet<string> RainMains = new(StringComparer.OrdinalIgnoreCase)
        {
            "Rain",
            "Drizzle",
            "Thunderstorm"
        };

        private static readonly Dictionary<string, string> ConditionMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Clear",        "sunny"  },
            { "Clouds",       "cloudy" },
            { "Rain",         "rainy"  },
            { "Drizzle",      "rainy"  },
            { "Thunderstorm", "storm"  },
        };

        public static WeatherDto MapToDto(OpenWeatherApiResponse payload)
        {
            var main = payload.Weather?.FirstOrDefault()?.Main ?? "";
            var condition = ConditionMap.TryGetValue(main, out var c) ? c : "cloudy";
            return new WeatherDto
            {
                IsDay      = ResolveIsDay(payload),
                IsRaining  = ResolveIsRaining(payload),
                Condition  = condition,
                Sunrise    = payload.Sys?.Sunrise ?? 0,
                Sunset     = payload.Sys?.Sunset  ?? 0,
            };
        }

        private static bool ResolveIsDay(OpenWeatherApiResponse payload)
        {
            if (payload.Sys is { Sunrise: > 0, Sunset: > 0 })
                return payload.Dt >= payload.Sys.Sunrise && payload.Dt < payload.Sys.Sunset;

            var icon = payload.Weather?.FirstOrDefault()?.Icon;
            if (!string.IsNullOrEmpty(icon))
                return icon.EndsWith("d", StringComparison.OrdinalIgnoreCase);

            return true;
        }

        private static bool ResolveIsRaining(OpenWeatherApiResponse payload)
        {
            var main = payload.Weather?.FirstOrDefault()?.Main;
            if (!string.IsNullOrEmpty(main) && RainMains.Contains(main))
                return true;

            if (HasPrecipitation(payload.Rain))
                return true;

            if (HasPrecipitation(payload.Snow))
                return true;

            return false;
        }

        private static bool HasPrecipitation(OpenWeatherPrecipitation? precip) =>
            precip != null && (precip.OneHour > 0 || precip.ThreeHours > 0);
    }
}
