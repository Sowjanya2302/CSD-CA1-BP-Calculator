using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BPCalculator;
using Xunit;

namespace BPCalculator.Tests
{
    public class BloodPressureTests
    {
        // Test normal readings for all four categories
        [Theory]
        [InlineData(80, 50, BPCategory.Low)]
        [InlineData(110, 70, BPCategory.Ideal)]
        [InlineData(130, 85, BPCategory.PreHigh)]
        [InlineData(150, 95, BPCategory.High)]
        public void Category_NormalReadings_ReturnsCorrectCategory(
            int systolic, int diastolic, BPCategory expected)
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            // Act
            var actual = bp.Category;

            // Assert
            Assert.Equal(expected, actual);
        }

        // Test category boundaries
        [Theory]
        [InlineData(89, 59, BPCategory.Low)]
        [InlineData(90, 59, BPCategory.Ideal)]
        [InlineData(89, 60, BPCategory.Ideal)]
        [InlineData(119, 79, BPCategory.Ideal)]
        [InlineData(120, 79, BPCategory.PreHigh)]
        [InlineData(119, 80, BPCategory.PreHigh)]
        [InlineData(139, 89, BPCategory.PreHigh)]
        [InlineData(140, 89, BPCategory.High)]
        [InlineData(139, 90, BPCategory.High)]
        [InlineData(70, 40, BPCategory.Low)]
        [InlineData(190, 100, BPCategory.High)]
        public void Category_BoundaryReadings_ReturnsCorrectCategory(
            int systolic, int diastolic, BPCategory expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            Assert.Equal(expected, bp.Category);
        }

        // Test that the higher category takes priority
        [Theory]
        [InlineData(145, 75, BPCategory.High)]
        [InlineData(110, 95, BPCategory.High)]
        [InlineData(125, 50, BPCategory.PreHigh)]
        [InlineData(100, 85, BPCategory.PreHigh)]
        public void Category_MixedReadings_ReturnsHigherCategory(
            int systolic, int diastolic, BPCategory expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            Assert.Equal(expected, bp.Category);
        }

        // Test valid input values
        [Theory]
        [InlineData(70, 40)]
        [InlineData(190, 100)]
        [InlineData(120, 80)]
        [InlineData(101, 100)]
        public void Validation_ValidReadings_ReturnsTrue(
            int systolic, int diastolic)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                bp,
                new ValidationContext(bp),
                results,
                true);

            Assert.True(isValid);
            Assert.Empty(results);
        }

        // Test values outside the allowed ranges
        [Theory]
        [InlineData(69, 50, "Invalid Systolic Value")]
        [InlineData(191, 80, "Invalid Systolic Value")]
        [InlineData(120, 39, "Invalid Diastolic Value")]
        [InlineData(120, 101, "Invalid Diastolic Value")]
        public void Validation_OutOfRangeReadings_ReturnsFalse(
            int systolic, int diastolic, string expectedError)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                bp,
                new ValidationContext(bp),
                results,
                true);

            Assert.False(isValid);
            Assert.Contains(results,
                result => result.ErrorMessage == expectedError);
        }

        // Test invalid relationship between pressure values
        [Theory]
        [InlineData(80, 80)]
        [InlineData(80, 90)]
        [InlineData(70, 100)]
        public void Validation_InvalidPressureRelationship_ReturnsFalse(
            int systolic, int diastolic)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                bp,
                new ValidationContext(bp),
                results,
                true);

            Assert.False(isValid);
            Assert.Contains(results, result =>
                result.ErrorMessage ==
                "Systolic pressure must be greater than diastolic pressure.");
        }
    }
}