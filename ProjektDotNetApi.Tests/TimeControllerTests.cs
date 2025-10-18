using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProjektDotNetApi.Tests
{
    public class TimeControllerTests : IClassFixture<WebApplicationFactory<global::Program>>
    {
        private readonly HttpClient _client;

        public TimeControllerTests(WebApplicationFactory<global::Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetTime_ReturnsUtcAndLocal()
        {
            var response = await _client.GetAsync("/api/time");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            Assert.Contains("utc", json);
            Assert.Contains("local", json);
            Assert.Contains("timezone", json);
        }
    }
}
