using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using System.Linq;

namespace LibraryManagementSystem.Pages.Admin
{
    public class SettingsModel : PageModel
    {
        [BindProperty]
        public string AdminUsername { get; set; }

        [BindProperty]
        public string AdminPassword { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        private readonly string path = Path.Combine(Directory.GetCurrentDirectory(), "users.txt");

        public void OnGet()
        {
            if (System.IO.File.Exists(path))
            {
                var lines = System.IO.File.ReadAllLines(path);
                var adminLine = lines.FirstOrDefault(l => l.Contains("Admin"));

                if (adminLine != null)
                {
                    var parts = adminLine.Split(',');
                    AdminUsername = parts[0];
                    AdminPassword = parts[1]; 
                }
            }
        }

        public IActionResult OnPost()
        {
            if (!System.IO.File.Exists(path))
            {
                ErrorMessage = "Users file not found!";
                return Page();
            }

            var lines = System.IO.File.ReadAllLines(path).ToList();
            var index = lines.FindIndex(l => l.Contains("Admin"));

            if (index >= 0)
            {
                var parts = lines[index].Split(',');

                if (parts.Length >= 6)
                {
                    
                    parts[0] = AdminUsername;
                    parts[1] = AdminPassword;

                    var newLine = string.Join(",", parts);
                    lines[index] = newLine;

                    System.IO.File.WriteAllLines(path, lines);

                    SuccessMessage = "Admin credentials updated successfully!";
                }
                else
                {
                    ErrorMessage = "Admin data format invalid!";
                }
            }
            else
            {
                ErrorMessage = "Admin user not found!";
            }

            return Page();
        }
    }
}
