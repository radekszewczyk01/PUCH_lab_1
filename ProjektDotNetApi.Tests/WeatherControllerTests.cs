using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProjektDotNetApi.Tests
{
    public class WeatherControllerTests : IClassFixture<WebApplicationFactory<global::Program>>
    {
        private readonly HttpClient _client;

    public WeatherControllerTests(WebApplicationFactory<global::Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetWeather_ReturnsWeatherArray()
        {
            var response = await _client.GetAsync("/api/weather");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Sunny", content);
        }
    }
}