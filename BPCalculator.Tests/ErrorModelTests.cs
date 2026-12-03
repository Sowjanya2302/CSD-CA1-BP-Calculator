using System.Diagnostics;
using BPCalculator.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BPCalculator.Tests
{
    public class ErrorModelTests
    {
        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("test-request-123", true)]
        public void ShowRequestId_ReturnsExpectedValue(
            string? requestId, bool expected)
        {
            var model = new ErrorModel(
                NullLogger<ErrorModel>.Instance);

            model.RequestId = requestId!;

            Assert.Equal(expected, model.ShowRequestId);
        }

        [Fact]
        public void OnGet_UsesCurrentActivityId()
        {
            var model = new ErrorModel(
                NullLogger<ErrorModel>.Instance);

            using var activity = new Activity("TestActivity");
            activity.Start();

            model.OnGet();

            Assert.Equal(activity.Id, model.RequestId);
            Assert.True(model.ShowRequestId);
        }

        [Fact]
        public void OnGet_UsesHttpContextTraceIdentifier()
        {
            var model = new ErrorModel(
                NullLogger<ErrorModel>.Instance);

            model.PageContext = new PageContext
            {
                HttpContext = new DefaultHttpContext()
            };

            model.HttpContext.TraceIdentifier = "test-trace-123";

            var previousActivity = Activity.Current;

            try
            {
                Activity.Current = null;

                model.OnGet();

                Assert.Equal("test-trace-123", model.RequestId);
            }
            finally
            {
                Activity.Current = previousActivity;
            }
        }
    }
}