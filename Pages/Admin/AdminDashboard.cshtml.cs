using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementSystem.Pages.Admin
{
    public class AdminDashboardModel : PageModel
    {
        public string Username { get; set; }

        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var user = HttpContext.Session.GetString("Username");

            if (role != "Admin")
            {
                //not admin return it on Login
                return RedirectToPage("/Home/Login");
            }

            Username = user;
            return Page();
        }
    }
}
