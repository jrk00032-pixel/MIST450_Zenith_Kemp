using Zenith.Models;

namespace Zenith.Services
{
    public interface IObservationRecommendationService
    {
        string GetSuitability(WeatherData weather);

        List<string> GetRecommendations(WeatherData weather);
    }
}