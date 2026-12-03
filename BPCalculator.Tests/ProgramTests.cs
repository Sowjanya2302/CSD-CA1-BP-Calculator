using BPCalculator;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace BPCalculator.Tests
{
    public class ProgramTests
    {
        [Fact]
        public void CreateHostBuilder_ReturnsHostBuilder()
        {
            var builder = Program.CreateHostBuilder(
                Array.Empty<string>());

            Assert.NotNull(builder);
            Assert.IsAssignableFrom<IHostBuilder>(builder);
        }

        [Fact]
        public void CreateHostBuilder_AcceptsArguments()
        {
            var args = new[]
            {
                "--environment", "Development"
            };

            var builder = Program.CreateHostBuilder(args);

            Assert.NotNull(builder);
        }
    }
}

