using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryManagementSystem.Pages.Home
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            //Delete all data from the session
            HttpContext.Session.Clear();

            // The user returned to Login
            return RedirectToPage("/Home/Login");
        }
    }
}