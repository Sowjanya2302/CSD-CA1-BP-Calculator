using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        [BindProperty]
        public BloodPressure BP { get; set; }

        // Set initial blood pressure values
        public void OnGet()
        {
            BP = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 60
            };
        }

        // Process submitted blood pressure values
        public IActionResult OnPost()
        {
            return Page();
        }
    }
}