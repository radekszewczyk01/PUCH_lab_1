using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProjektDotNetApi.Tests
{
    public class HelloControllerTests : IClassFixture<WebApplicationFactory<global::Program>>
    {
        private readonly HttpClient _client;

    public HelloControllerTests(WebApplicationFactory<global::Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetHello_ReturnsHelloWorld()
        {
            var response = await _client.GetAsync("/api/hello");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Equal("Hello, World!", content);
        }

        [Fact]
        public async Task PostHello_ReturnsHelloName()
        {
            var name = "Alice";
            var content = new StringContent($"\"{name}\"", Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/hello", content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Assert.Equal("Hello, Alice!", result);
        }
    }
}