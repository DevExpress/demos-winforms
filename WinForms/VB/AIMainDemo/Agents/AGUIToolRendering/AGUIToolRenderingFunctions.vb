#If NET
using System.ComponentModel;
using System.Threading.Tasks;
using DevExpress.AI.Demos.Models;
using DevExpress.AI.Demos.Services.AGUIToolRendering;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIToolRendering {
    public class AGUIToolRenderingFunctions {
        readonly AGUIToolRenderingWeatherService weatherService;

        public AGUIToolRenderingFunctions(AGUIToolRenderingWeatherService weatherService) {
            this.weatherService = weatherService;
        }

        public AIFunction GetWeatherTool()
            => AIFunctionFactory.Create(GetWeather, "GetWeather",
                "Returns the current weather and 5-day forecast for a specified city as JSON.");

        [Description("Gets current weather and 5-day forecast for a specified city. Returns a beautifully formatted weather widget with temperature, humidity, wind speed, and daily forecasts.")]
        // The AG-UI server serializes the returned object to JSON, which the weather widget reads from the tool result.
        async Task<WeatherWidgetData> GetWeather(
            [Description("The name of the city to get weather for (e.g., 'London', 'New York', 'Tokyo')")] string cityName) {
            return await weatherService.GetWeatherAsync(cityName).ConfigureAwait(false);
        }
    }
}
#End If
