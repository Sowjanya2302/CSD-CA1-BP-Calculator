using System.Linq;
using BPCalculator;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using Xunit;

namespace BPCalculator.Tests
{
    public class ProgramTests
    {
        [Fact]
        public void CreateHostBuilder_ReturnsHostBuilder()
        {
            var builder = Program.CreateHostBuilder(
                System.Array.Empty<string>());

            Assert.NotNull(builder);
            Assert.IsAssignableFrom<IHostBuilder>(builder);
        }

        [Fact]
        public void CreateHostBuilder_AcceptsArguments()
        {
            var builder = Program.CreateHostBuilder(
                new[] { "--environment", "Development" });

            Assert.NotNull(builder);
        }

        [Fact]
        public void ConfigureApplicationLogging_UsesJsonConsole()
        {
            var services = new ServiceCollection();

            services.AddLogging(
                Program.ConfigureApplicationLogging);

            using var provider = services.BuildServiceProvider();

            var options = provider.GetRequiredService<
                IOptions<ConsoleLoggerOptions>>();

            Assert.Equal("json", options.Value.FormatterName);

            var providers = provider
                .GetServices<ILoggerProvider>()
                .ToList();

            Assert.Single(providers);
            Assert.IsType<ConsoleLoggerProvider>(providers[0]);
        }
    }
}