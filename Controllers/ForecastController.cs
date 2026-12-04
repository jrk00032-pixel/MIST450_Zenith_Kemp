using Microsoft.AspNetCore.Mvc;
using Zenith.Services;

namespace Zenith.Controllers
{
    public class ForecastController : Controller
    {
        private readonly INOAAWeatherService _weatherService;
        private readonly IObservationRecommendationService _recommendationService;

        public ForecastController(
            INOAAWeatherService weatherService,
            IObservationRecommendationService recommendationService)
        {
            _weatherService = weatherService;
            _recommendationService = recommendationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Results(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ViewBag.Error = "Please enter a city.";
                return View("Index");
            }

            try
            {
                var weather = await _weatherService.GetWeatherAsync(city);

                ViewBag.Suitability =
                    _recommendationService.GetSuitability(weather);

                ViewBag.Recommendations =
                    _recommendationService.GetRecommendations(weather);

                return View(weather);
            }
            catch (Exception)
            {
                ViewBag.Error = "Unable to retrieve weather data.";
                return View("Index");
            }
        }
    }
}