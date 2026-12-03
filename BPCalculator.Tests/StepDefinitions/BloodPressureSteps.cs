using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BPCalculator;
using Reqnroll;
using Xunit;

namespace BPCalculator.Tests.StepDefinitions
{
    [Binding]
    public class BloodPressureSteps
    {
        private readonly BloodPressure _bp = new();
        private string _category = string.Empty;
        private bool _isValid;
        private int _pulsePressure;

        [Given("my systolic pressure is (.*)")]
        public void GivenSystolicPressure(int systolic)
        {
            _bp.Systolic = systolic;
        }

        [Given("my diastolic pressure is (.*)")]
        public void GivenDiastolicPressure(int diastolic)
        {
            _bp.Diastolic = diastolic;
        }

        [When("my blood pressure category is calculated")]
        public void WhenCategoryIsCalculated()
        {
            _category = _bp.Category.ToString();
        }

        [Then("my blood pressure category should be \"(.*)\"")]
        public void ThenCategoryShouldBe(string expected)
        {
            Assert.True(
                string.Equals(
                    expected,
                    _category,
                    StringComparison.OrdinalIgnoreCase),
                $"Expected {expected}, but received {_category}");
        }

        [When("my blood pressure readings are validated")]
        public void WhenReadingsAreValidated()
        {
            var results = new List<ValidationResult>();

            _isValid = Validator.TryValidateObject(
                _bp,
                new ValidationContext(_bp),
                results,
                true);
        }

        [Then("the readings should be invalid")]
        public void ThenReadingsShouldBeInvalid()
        {
            Assert.False(_isValid);
        }

        [When("my pulse pressure is calculated")]
        public void WhenPulsePressureIsCalculated()
        {
            _pulsePressure = _bp.PulsePressure;
        }

        [Then("my pulse pressure should be (.*) mmHg")]
        public void ThenPulsePressureShouldBe(int expected)
        {
            Assert.Equal(expected, _pulsePressure);
        }
    }
}