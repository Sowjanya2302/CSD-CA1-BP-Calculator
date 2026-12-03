using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class ApplicationIntegrationTests
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public ApplicationIntegrationTests(
            WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Index")]
        [InlineData("/Privacy")]
        [InlineData("/Error")]
        public async Task GetPages_ReturnSuccessStatus(string url)
        {
            using var client = _factory.CreateClient();

            var response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HomePage_ReturnsHtml()
        {
            using var client = _factory.CreateClient();

            var response = await client.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(
                "text/html",
                response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task UnknownPage_ReturnsNotFound()
        {
            using var client = _factory.CreateClient();

            var response = await client.GetAsync("/nonexistent-page");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Theory]
        [InlineData("Development")]
        [InlineData("Production")]
        public async Task Application_StartsInBothEnvironments(
            string environment)
        {
            using var factory = _factory.WithWebHostBuilder(
                builder => builder.UseEnvironment(environment));

            using var client = factory.CreateClient();

            var response = await client.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}


