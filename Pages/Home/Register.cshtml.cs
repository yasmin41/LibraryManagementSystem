using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryManagementSystem.Models;
using System.IO;


namespace LibraryManagementSystem.Pages.Home
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public AppUser Input { get; set; }

        [BindProperty]
        public string ConfirmPassword { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Input.Username) ||
                string.IsNullOrWhiteSpace(Input.Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword) ||
                string.IsNullOrWhiteSpace(Input.FullName) ||
                string.IsNullOrWhiteSpace(Input.Phone) ||
                string.IsNullOrWhiteSpace(Input.Email))
            {
                ErrorMessage = "All fields are required.";
                return Page();
            }

            if (Input.Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            var path = "users.txt";
            if (!System.IO.File.Exists(path))
                System.IO.File.Create(path).Close();

            var lines = System.IO.File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 1 && parts[0].Trim() == Input.Username)
                {
                    ErrorMessage = "Username already exists.";
                    return Page();
                }
                if (parts.Length >= 5 && parts[4].Trim().ToLower() == Input.Email.ToLower())
                {
                    ErrorMessage = "Email already registered.";
                    return Page();
                }
            }

            var newLine = $"{Input.Username},{Input.Password},{Input.FullName},{Input.Phone},{Input.Email},false";
            System.IO.File.AppendAllText(path, newLine + "\n");

            SuccessMessage = "Registration successful! You can now log in.";
            Input = new AppUser();
            ConfirmPassword = string.Empty;

            return Page();
        }
    }
}