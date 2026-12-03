using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using BPCalculator.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BPCalculator.Tests
{
    public class RazorViewTests
    {
        private static IRazorPage CreateView(
            string path,
            ViewDataDictionary viewData,
            StringWriter writer)
        {
            var items = new RazorCompiledItemLoader()
                .LoadItems(typeof(Program).Assembly);

            var item = items.Single(x => x.Identifier == path);

            var page = (IRazorPage)
                Activator.CreateInstance(item.Type, true)!;

            var httpContext = new DefaultHttpContext();

            page.ViewContext = new ViewContext
            {
                HttpContext = httpContext,
                ViewData = viewData,
                Writer = writer
            };

            var pageContext = new PageContext
            {
                HttpContext = httpContext,
                ViewData = viewData
            };

            var contextProperty = item.Type.GetProperty(
                "PageContext");

            contextProperty?.SetValue(page, pageContext);

            var encoderProperty = item.Type.GetProperty(
                "HtmlEncoder");

            encoderProperty?.SetValue(
                page, HtmlEncoder.Default);

            return page;
        }

        [Theory]
        [InlineData("test-request-123", true)]
        [InlineData("", false)]
        public async Task ErrorView_DisplaysRequestIdCorrectly(
            string requestId,
            bool shouldDisplay)
        {
            var model = new ErrorModel(
                NullLogger<ErrorModel>.Instance)
            {
                RequestId = requestId
            };

            var viewData = new ViewDataDictionary<ErrorModel>(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary())
            {
                Model = model
            };

            using var writer = new StringWriter();

            var page = CreateView(
                "/Pages/Error.cshtml",
                viewData,
                writer);

            await page.ExecuteAsync();

            var html = writer.ToString();

            Assert.Contains(
                "An error occurred", html);

            Assert.Equal("Error", viewData["Title"]);

            if (shouldDisplay)
            {
                Assert.Contains("Request ID:", html);
                Assert.Contains(requestId, html);
            }
            else
            {
                Assert.DoesNotContain("Request ID:", html);
            }
        }

        [Fact]
        public async Task PrivacyView_DisplaysPrivacyTitle()
        {
            var model = new PrivacyModel(
                NullLogger<PrivacyModel>.Instance);

            var viewData =
                new ViewDataDictionary<PrivacyModel>(
                    new EmptyModelMetadataProvider(),
                    new ModelStateDictionary())
                {
                    Model = model
                };

            using var writer = new StringWriter();

            var page = CreateView(
                "/Pages/Privacy.cshtml",
                viewData,
                writer);

            await page.ExecuteAsync();

            Assert.Equal(
                "Privacy Policy", viewData["Title"]);

            Assert.Contains(
                "Privacy Policy", writer.ToString());
        }

        [Fact]
        public async Task ViewStart_SelectsCorrectLayout()
        {
            var viewData = new ViewDataDictionary(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary());

            using var writer = new StringWriter();

            var page = CreateView(
                "/Pages/_ViewStart.cshtml",
                viewData,
                writer);

            await page.ExecuteAsync();

            Assert.Equal("_Layout", page.Layout);
        }
    }
}