using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BPCalculator
{
    // BP categories
    public enum BPCategory
    {
        [Display(Name = "Low Blood Pressure")] Low,
        [Display(Name = "Ideal Blood Pressure")] Ideal,
        [Display(Name = "Pre-High Blood Pressure")] PreHigh,
        [Display(Name = "High Blood Pressure")] High
    }

    public class BloodPressure : IValidatableObject
    {
        public const int SystolicMin = 70;
        public const int SystolicMax = 190;
        public const int DiastolicMin = 40;
        public const int DiastolicMax = 100;

        [Range(SystolicMin, SystolicMax, ErrorMessage = "Invalid Systolic Value")]
        public int Systolic { get; set; }

        [Range(DiastolicMin, DiastolicMax, ErrorMessage = "Invalid Diastolic Value")]
        public int Diastolic { get; set; }

        public int PulsePressure => Systolic - Diastolic;

        // Calculate BP category
        public BPCategory Category
        {
            get
            {
                if (Systolic >= 140 || Diastolic >= 90)
                    return BPCategory.High;

                if (Systolic >= 120 || Diastolic >= 80)
                    return BPCategory.PreHigh;

                if (Systolic >= 90 || Diastolic >= 60)
                    return BPCategory.Ideal;

                return BPCategory.Low;
            }
        }

        // Validate the relationship between pressure values
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Systolic <= Diastolic)
            {
                yield return new ValidationResult(
                    "Systolic pressure must be greater than diastolic pressure.",
                    new[] { nameof(Systolic), nameof(Diastolic) });
            }
        }
    }
}