using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        private readonly ILogger<BloodPressureModel> _logger;

        public BloodPressureModel(
            ILogger<BloodPressureModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public BloodPressure BP { get; set; } = new();

        public void OnGet()
        {
            BP = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 60
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning(
                    "Blood pressure submission rejected. " +
                    "ValidationErrors: {ValidationErrors}",
                    ModelState.ErrorCount);

                return Page();
            }

            _logger.LogInformation(
                "Blood pressure calculation completed successfully");

            return Page();
        }
    }
}
