using Zenith.Models;

namespace Zenith.Services
{
    public class ObservationRecommendationService
        : IObservationRecommendationService
    {
        public string GetSuitability(WeatherData weather)
        {
            if (weather.CloudCover >= 70 ||
                weather.PrecipitationProbability >= 50 ||
                weather.WindSpeed >= 20)
            {
                return "Poor";
            }

            if (weather.CloudCover == null ||
                weather.PrecipitationProbability == null)
            {
                return "Insufficient Weather Data";
            }

            if (weather.CloudCover <= 25 &&
                weather.PrecipitationProbability <= 10 &&
                weather.WindSpeed <= 10)
            {
                return "Excellent";
            }

            if (weather.CloudCover <= 50 &&
                weather.PrecipitationProbability <= 25 &&
                weather.WindSpeed <= 15)
            {
                return "Good";
            }

            return "Fair";
        }

        public List<string> GetRecommendations(WeatherData weather)
        {
            var recommendations = new List<string>();

            if (weather.CloudCover <= 25 &&
                weather.PrecipitationProbability <= 10 &&
                weather.WindSpeed <= 10)
            {
                recommendations.Add("Astronomy Telescope");
                recommendations.Add("Stargazing Binoculars");
                recommendations.Add("Astrophotography Camera");
            }

            if (weather.Humidity >= 70)
            {
                recommendations.Add("Telescope Dew Heater");
                recommendations.Add("Dew Shield");
            }

            if (weather.TemperatureUnit == "F" &&
                weather.Temperature <= 40)
            {
                recommendations.Add("Thermal Clothing");
                recommendations.Add("Rechargeable Hand Warmers");
            }

            if (weather.WindSpeed >= 10)
            {
                recommendations.Add("Heavy-Duty Telescope Tripod");
            }

            if (weather.CloudCover >= 70 ||
                weather.PrecipitationProbability >= 50)
            {
                recommendations.Add("Astronomy Books");
                recommendations.Add("Indoor Planetarium Experience");
            }

            if (recommendations.Count == 0)
            {
                recommendations.Add("Red-Light Astronomy Flashlight");
                recommendations.Add("Star Chart");
            }

            return recommendations;
        }
    }
}