using BPCalculator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace BPCalculator.Tests
{
    public class StartupTests
    {
        [Fact]
        public void Constructor_StoresConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .Build();

            var startup = new Startup(configuration);

            Assert.Same(configuration, startup.Configuration);
        }

        [Fact]
        public void ConfigureServices_RegistersRazorPages()
        {
            var configuration = new ConfigurationBuilder()
                .Build();

            var startup = new Startup(configuration);

            var services = new ServiceCollection();

            startup.ConfigureServices(services);

            Assert.Contains(services, service =>
                service.ServiceType ==
                typeof(IConfigureOptions<RazorPagesOptions>));
        }

        [Theory]
        [InlineData("Development")]
        [InlineData("Production")]
        public async Task Configure_RegistersMiddleware(
            string environment)
        {
            var builder = WebApplication.CreateBuilder(
                new WebApplicationOptions
                {
                    EnvironmentName = environment,
                    ApplicationName =
                        typeof(Startup).Assembly.GetName().Name
                });

            var startup = new Startup(builder.Configuration);

            startup.ConfigureServices(builder.Services);

            await using var app = builder.Build();

            var pipeline = new ApplicationBuilder(app.Services);

            startup.Configure(pipeline, app.Environment);

            Assert.NotEmpty(
                ((IEndpointRouteBuilder)
                    pipeline.Properties["__EndpointRouteBuilder"]!)
                    .DataSources);
        }
    }
}