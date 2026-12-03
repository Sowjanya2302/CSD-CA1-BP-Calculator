using BPCalculator.Pages;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BPCalculator.Tests
{
    public class PrivacyModelTests
    {
        [Fact]
        public void OnGet_CompletesWithoutException()
        {
            var model = new PrivacyModel(
                NullLogger<PrivacyModel>.Instance);

            var exception = Record.Exception(
                () => model.OnGet());

            Assert.Null(exception);
        }
    }
}