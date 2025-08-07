using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using LibraryManagementSystem.Models;
using System.IO;



namespace LibraryManagementSystem.Pages.Home
{
    public class LoginModel : PageModel
    {
            [BindProperty]
        public AppUser Input { get; set; }


        public string ErrorMessage { get; set; }

            public IActionResult OnPost()
            {
                if (string.IsNullOrWhiteSpace(Input.Username) || string.IsNullOrWhiteSpace(Input.Password))
                {
                    ErrorMessage = "Please enter username and password.";
                    return Page();
                }

                var path = "users.txt";
                if (!System.IO.File.Exists(path))
                {
                    ErrorMessage = "Users file not found.";
                    return Page();
                }

                var lines = System.IO.File.ReadAllLines(path);

                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length != 6) continue;

                 var user = new AppUser
                {
                        Username = parts[0].Trim(),
                        Password = parts[1].Trim(),
                        FullName = parts[2].Trim(),
                        Phone = parts[3].Trim(),
                        Email = parts[4].Trim(),
                        IsAdmin = parts[5].Trim().ToLower() == "true"
                    };

                    if (Input.Username == user.Username && Input.Password == user.Password)
                    {
                        HttpContext.Session.SetString("UserRole", user.IsAdmin ? "Admin" : "User");
                        HttpContext.Session.SetString("Username", user.Username);

                        if (user.IsAdmin)
                            return RedirectToPage("/Admin/AdminDashboard");
                        else
                            return RedirectToPage("/UserDashboard/UserDashboard");
                    }
                }

                ErrorMessage = "Invalid username or password.";
                return Page();
            }
        }
    }
