using System.Net;
using System.Threading.Tasks;
using BPCalculator;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class HealthCheckTests
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public HealthCheckTests(
            WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task HealthEndpoint_ReturnsHealthy()
        {
            using var client = _factory.CreateClient();

            var response = await client.GetAsync("/health");

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);

            Assert.Equal(
                "Healthy",
                await response.Content.ReadAsStringAsync());
        }
    }
}