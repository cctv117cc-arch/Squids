using Microsoft.AspNetCore.Mvc;
using Sqids;
using SquidsApi.SqidExtensions;

namespace SquidsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly SqidsEncoder<int> _sqids = new(new SqidsOptions
        {
            Alphabet = "FxnXM1kBN6cuhsAvjW3Co7l2RePyY8DwaU04Tzt9fHQrqSVKdpimLGIJOgb5ZE",
            MinLength = 8
        });

        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        private IList<WeatherForecast> weatherForecasts = new List<WeatherForecast>
        {
            new WeatherForecast
            {
                Id = 1,
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            },
            new WeatherForecast
            {
                Id = 2,
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(2)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            },
            new WeatherForecast
            {
                Id = 3,
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(3)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            },
        };

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            return weatherForecasts.ToArray();
        }

        [HttpGet("{id}")]
        public WeatherForecast? Get([FromRoute, FromSqid] int id)
        {

            return weatherForecasts.FirstOrDefault(x => x.Id == id);
        }
    }
}
