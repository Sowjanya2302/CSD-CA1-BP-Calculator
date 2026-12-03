using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class FormSubmissionTests
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public FormSubmissionTests(
            WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        // Retrieve the anti-forgery token from the form
        private async Task<string> GetAntiForgeryToken(
            HttpClient client)
        {
            var html = await client.GetStringAsync("/");

            var match = Regex.Match(
                html,
                @"<input\b(?=[^>]*\bname=""__RequestVerificationToken"")(?=[^>]*\bvalue=""([^""]+)"")[^>]*>",
                RegexOptions.IgnoreCase);

            Assert.True(match.Success,
                "Anti-forgery token was not found.");

            return WebUtility.HtmlDecode(match.Groups[1].Value);
        }

        // Submit blood pressure values
        private async Task<HttpResponseMessage> SubmitReading(
            HttpClient client, int systolic, int diastolic)
        {
            var token = await GetAntiForgeryToken(client);

            var formData = new Dictionary<string, string>
            {
                ["BP.Systolic"] = systolic.ToString(),
                ["BP.Diastolic"] = diastolic.ToString(),
                ["__RequestVerificationToken"] = token
            };

            using var content = new FormUrlEncodedContent(formData);

            return await client.PostAsync("/", content);
        }

        // Verify all four blood pressure categories
        [Theory]
        [InlineData(80, 50, "Low Blood Pressure")]
        [InlineData(110, 70, "Ideal Blood Pressure")]
        [InlineData(130, 85, "Pre-High Blood Pressure")]
        [InlineData(150, 95, "High Blood Pressure")]
        public async Task ValidSubmission_DisplaysCorrectCategory(
            int systolic, int diastolic, string expected)
        {
            using var client = _factory.CreateClient();

            using var response = await SubmitReading(
                client, systolic, diastolic);

            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(expected, html);
        }

        // Verify invalid input validation
        [Theory]
        [InlineData(69, 50, "Invalid Systolic Value")]
        [InlineData(191, 80, "Invalid Systolic Value")]
        [InlineData(120, 39, "Invalid Diastolic Value")]
        [InlineData(120, 101, "Invalid Diastolic Value")]
        [InlineData(80, 80,
            "Systolic pressure must be greater than diastolic pressure.")]
        [InlineData(80, 90,
            "Systolic pressure must be greater than diastolic pressure.")]
        public async Task InvalidSubmission_DisplaysValidationError(
            int systolic, int diastolic, string expectedError)
        {
            using var client = _factory.CreateClient();

            using var response = await SubmitReading(
                client, systolic, diastolic);

            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(expectedError, html);

            Assert.DoesNotContain("Low Blood Pressure", html);
            Assert.DoesNotContain("Ideal Blood Pressure", html);
            Assert.DoesNotContain("Pre-High Blood Pressure", html);
            Assert.DoesNotContain("High Blood Pressure", html);
        }

        // Verify CSRF protection
        [Fact]
        public async Task SubmissionWithoutToken_ReturnsBadRequest()
        {
            using var client = _factory.CreateClient();

            var formData = new Dictionary<string, string>
            {
                ["BP.Systolic"] = "120",
                ["BP.Diastolic"] = "80"
            };

            using var content = new FormUrlEncodedContent(formData);

            using var response = await client.PostAsync("/", content);

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }
    }
}