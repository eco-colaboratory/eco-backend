using Application.DTOs.Weather;

namespace Application.Helpers
{
    public static class WeatherHelper
    {
        private static readonly HashSet<string> StormMains = new(StringComparer.OrdinalIgnoreCase)
        {
            "Thunderstorm",
            "Squall",
            "Tornado"
        };

        private static readonly HashSet<string> RainMains = new(StringComparer.OrdinalIgnoreCase)
        {
            "Rain",
            "Drizzle"
        };

        private static readonly Dictionary<string, string> ConditionMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Clear",  "sunny"  },
            { "Clouds", "cloudy" },
            { "Rain",   "rainy"  },
            { "Drizzle", "rainy" },
            { "Thunderstorm", "storm" },
        };

        public static WeatherDto MapToDto(OpenWeatherApiResponse payload)
        {
            var condition = ResolveCondition(payload);
            return new WeatherDto
            {
                IsDay     = ResolveIsDay(payload),
                IsRaining = condition is "rainy" or "storm",
                Condition = condition,
                Sunrise   = payload.Sys?.Sunrise ?? 0,
                Sunset    = payload.Sys?.Sunset  ?? 0,
            };
        }

        private static string ResolveCondition(OpenWeatherApiResponse payload)
        {
            var main = payload.Weather?.FirstOrDefault()?.Main ?? "";

            if (StormMains.Contains(main))
                return "storm";

            if (string.Equals(main, "Snow", StringComparison.OrdinalIgnoreCase))
                return "cloudy";

            if (RainMains.Contains(main) || HasPrecipitation(payload.Rain))
                return "rainy";

            if (ConditionMap.TryGetValue(main, out var mapped))
                return mapped;

            return "cloudy";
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

        private static bool HasPrecipitation(OpenWeatherPrecipitation? precip) =>
            precip != null && (precip.OneHour > 0 || precip.ThreeHours > 0);
    }
}
