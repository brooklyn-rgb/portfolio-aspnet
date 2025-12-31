using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PortfolioApp.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public ContactForm Contact { get; set; } = new ContactForm();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // In a real application, you would:
            // 1. Send email
            // 2. Save to database
            // 3. Send notification

            TempData["SuccessMessage"] = "Thank you for your message! I'll get back to you soon.";
            return RedirectToPage("/Contact");
        }

        public class ContactForm
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Subject { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public bool Newsletter { get; set; }
        }
    }
}