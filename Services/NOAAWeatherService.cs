using System.Xml;
using Zenith.Models;
using System.Text.Json;
using System.Globalization;

namespace Zenith.Services
{
    public class NOAAWeatherService : INOAAWeatherService
    {
        private readonly HttpClient _httpClient;

        public NOAAWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Zenith/1.0 (Student Weather Application)");
        }

        public async Task<WeatherData> GetWeatherAsync(string city)
        {
            // Step 1: Get geographical coordinates for the city

            string geoUrl =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=10&language=en&format=json";

            var geoResponse = await _httpClient.GetAsync(geoUrl);

            geoResponse.EnsureSuccessStatusCode();

            using var geoJson = JsonDocument.Parse(
                await geoResponse.Content.ReadAsStringAsync());

            if (!geoJson.RootElement.TryGetProperty("results", out var results))
            {
                throw new Exception("City not found.");
            }

            var locations = results.EnumerateArray()
                .Where(location =>
                    location.GetProperty("country_code").GetString() == "US")
                .ToList();

            if (locations.Count == 0)
            {
                throw new Exception("United States city not found.");
            }

            var location = locations[0];

            double latitude = location.GetProperty("latitude").GetDouble();
            double longitude = location.GetProperty("longitude").GetDouble();

            string cityName = location.GetProperty("name").GetString()
                ?? city;

            // Step 2: Ask NOAA for the forecast grid

            string pointsUrl = FormattableString.Invariant(
                $"https://api.weather.gov/points/{latitude},{longitude}");

            var pointsResponse = await _httpClient.GetAsync(pointsUrl);

            pointsResponse.EnsureSuccessStatusCode();

            using var pointsJson = JsonDocument.Parse(
                await pointsResponse.Content.ReadAsStringAsync());

            string forecastUrl = pointsJson.RootElement
                .GetProperty("properties")
                .GetProperty("forecast")
                .GetString()!;

            // Step 3: Retrieve the NOAA forecast

            var forecastResponse =
                await _httpClient.GetAsync(forecastUrl);

            forecastResponse.EnsureSuccessStatusCode();

            using var forecastJson = JsonDocument.Parse(
                await forecastResponse.Content.ReadAsStringAsync());

            var periods = forecastJson.RootElement
                .GetProperty("properties")
                .GetProperty("periods");

            // Find the first nighttime forecast

            var nightPeriod = periods.EnumerateArray()
                .FirstOrDefault(period =>
                    !period.GetProperty("isDaytime").GetBoolean());

            if (nightPeriod.ValueKind == JsonValueKind.Undefined)
            {
                throw new Exception("Nighttime forecast unavailable.");
            }

            // Step 4: Extract weather information

            decimal temperature = nightPeriod
                .GetProperty("temperature").GetDecimal();

            string temperatureUnit = nightPeriod
                .GetProperty("temperatureUnit").GetString() ?? "F";

            string condition = nightPeriod
                .GetProperty("shortForecast").GetString()
                ?? "Unknown";

            string windSpeedText = nightPeriod
                .GetProperty("windSpeed").GetString()
                ?? "";

            decimal windSpeed = 0;

            decimal.TryParse(
                windSpeedText.Split(' ')[0],
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out windSpeed);

            decimal? precipitation = null;

            if (nightPeriod.TryGetProperty(
                "probabilityOfPrecipitation", out var precipitationElement))
            {
                if (precipitationElement.TryGetProperty(
                    "value", out var probabilityValue) &&
                    probabilityValue.ValueKind == JsonValueKind.Number)
                {
                    precipitation = probabilityValue.GetDecimal();
                }
            }

            // Retrieve additional NOAA grid data

            string gridUrl = pointsJson.RootElement
                .GetProperty("properties")
                .GetProperty("forecastGridData")
                .GetString()!;

            var gridResponse = await _httpClient.GetAsync(gridUrl);

            gridResponse.EnsureSuccessStatusCode();

            using var gridJson = JsonDocument.Parse(
                await gridResponse.Content.ReadAsStringAsync());

            var gridProperties = gridJson.RootElement
                .GetProperty("properties");

            var forecastTime = nightPeriod
                .GetProperty("startTime").GetDateTimeOffset();

            decimal? cloudCover = GetGridValue(
                gridProperties, "skyCover", forecastTime);

            decimal? humidity = GetGridValue(
                gridProperties, "relativeHumidity", forecastTime);

            // Step 5: Return the WeatherData model

            return new WeatherData
            {
                City = cityName,
                Temperature = temperature,
                TemperatureUnit = temperatureUnit,
                WindSpeed = windSpeed,
                WindSpeedUnit = "mph",
                PrecipitationProbability = precipitation,
                WeatherCondition = condition,

                ForecastDate = nightPeriod
                    .GetProperty("startTime").GetDateTime(),

                IsDaytime = nightPeriod
                    .GetProperty("isDaytime").GetBoolean(),

                CloudCover = cloudCover,
                Humidity = humidity
            };
        }

        // Helper method for retrieving NOAA grid values

        private decimal? GetGridValue(
            JsonElement properties,
            string propertyName,
            DateTimeOffset forecastTime)
        {
            if (!properties.TryGetProperty(propertyName, out var property))
            {
                return null;
            }

            foreach (var item in property.GetProperty("values").EnumerateArray())
            {
                var validTime = item.GetProperty("validTime")
                    .GetString()!.Split('/');

                var startTime = DateTimeOffset.Parse(validTime[0]);
                var duration = XmlConvert.ToTimeSpan(validTime[1]);
                var endTime = startTime.Add(duration);

                if (forecastTime >= startTime && forecastTime < endTime)
                {
                    var value = item.GetProperty("value");

                    if (value.ValueKind == JsonValueKind.Number)
                    {
                        return value.GetDecimal();
                    }

                    return null;
                }
            }

            return null;
        }
    }
}