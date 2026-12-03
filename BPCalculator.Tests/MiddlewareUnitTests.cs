using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace BPCalculator.Tests
{
    public class MiddlewareUnitTests
    {
        private sealed class RecordingMiddleware
            : IMiddlewareConfiguration
        {
            public List<string> Calls { get; } = new();

            public void DeveloperExceptionPage(
                IApplicationBuilder app)
                => Calls.Add("DeveloperExceptionPage");

            public void ExceptionHandler(
                IApplicationBuilder app)
                => Calls.Add("ExceptionHandler");

            public void StaticFiles(
                IApplicationBuilder app)
                => Calls.Add("StaticFiles");

            public void Routing(
                IApplicationBuilder app)
                => Calls.Add("Routing");

            public void Authorization(
                IApplicationBuilder app)
                => Calls.Add("Authorization");

            public void Endpoints(
                IApplicationBuilder app)
                => Calls.Add("Endpoints");
        }

        private sealed class TestEnvironment
            : IWebHostEnvironment
        {
            public string EnvironmentName { get; set; }
                = "Development";

            public string ApplicationName { get; set; }
                = "BPCalculator";

            public string ContentRootPath { get; set; }
                = string.Empty;

            public string WebRootPath { get; set; }
                = string.Empty;

            public IFileProvider ContentRootFileProvider
                { get; set; } = new NullFileProvider();

            public IFileProvider WebRootFileProvider
                { get; set; } = new NullFileProvider();
        }

        [Theory]
        [InlineData("Development", "DeveloperExceptionPage")]
        [InlineData("Production", "ExceptionHandler")]
        [InlineData("Staging", "ExceptionHandler")]
        public void Configure_UsesCorrectMiddlewareInOrder(
            string environment,
            string expectedExceptionMiddleware)
        {
            var configuration =
                new ConfigurationBuilder().Build();

            var middleware = new RecordingMiddleware();

            var startup =
                new Startup(configuration, middleware);

            using var services =
                new ServiceCollection()
                    .BuildServiceProvider();

            var app = new ApplicationBuilder(services);

            var env = new TestEnvironment
            {
                EnvironmentName = environment
            };

            startup.Configure(app, env);

            Assert.Equal(
                new[]
                {
                    expectedExceptionMiddleware,
                    "StaticFiles",
                    "Routing",
                    "Authorization",
                    "Endpoints"
                },
                middleware.Calls);
        }
    }
}