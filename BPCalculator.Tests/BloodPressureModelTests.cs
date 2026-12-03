using Microsoft.Extensions.Logging.Abstractions;
using BPCalculator.Pages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Xunit;

namespace BPCalculator.Tests
{
    public class BloodPressureModelTests
    {
        [Fact]
        public void OnGet_SetsDefaultBloodPressure()
        {
            // Arrange
            var model = new BloodPressureModel(
    NullLogger<BloodPressureModel>.Instance);

            // Act
            model.OnGet();

            // Assert
            Assert.NotNull(model.BP);
            Assert.Equal(100, model.BP.Systolic);
            Assert.Equal(60, model.BP.Diastolic);
            Assert.Equal(BPCategory.Ideal, model.BP.Category);
        }

        [Fact]
        public void OnPost_ReturnsPageResult()
        {
            var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance){
                BP = new BloodPressure
                {
                    Systolic = 120,
                    Diastolic = 80
                }
            };

            var result = model.OnPost();

            Assert.IsType<PageResult>(result);
        }

        [Fact]
        public void OnPost_PreservesSubmittedValues()
        {
            var model = new BloodPressureModel(NullLogger<BloodPressureModel>.Instance){
                BP = new BloodPressure
                {
                    Systolic = 150,
                    Diastolic = 95
                }
            };

            model.OnPost();

            Assert.Equal(150, model.BP.Systolic);
            Assert.Equal(95, model.BP.Diastolic);
            Assert.Equal(BPCategory.High, model.BP.Category);
        }
    }
}