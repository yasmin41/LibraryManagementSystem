using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        public List<AppUser> Users { get; set; } = new();

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public AppUser EditUser { get; set; }

        private readonly string path = Path.Combine(Directory.GetCurrentDirectory(), "users.txt");

        public void OnGet(string usernameToEdit = null)
        {
            LoadUsers();

            if (!string.IsNullOrEmpty(usernameToEdit))
            {
                EditUser = Users.FirstOrDefault(u => u.Username == usernameToEdit);
            }
        }

        public IActionResult OnPostDelete()
        {
            LoadUsers();

            var userToDelete = Users.FirstOrDefault(u => u.Username == Username);

            if (userToDelete != null && userToDelete.Role != "Admin")
            {
                var lines = System.IO.File.ReadAllLines(path).ToList();
                lines.RemoveAll(l => l.StartsWith(Username + ","));
                System.IO.File.WriteAllLines(path, lines);
            }

            return RedirectToPage();
        }

        public IActionResult OnPostEdit()
        {
            if (EditUser == null || string.IsNullOrEmpty(EditUser.Username))
                return Page();

            var lines = System.IO.File.ReadAllLines(path).ToList();
            var index = lines.FindIndex(l => l.StartsWith(EditUser.Username + ","));

            if (index >= 0)
            {
                var oldParts = lines[index].Split(',');
                // Keep all other fields same, only update IsAdmin
                oldParts[5] = EditUser.Role == "Admin" ? "true" : "false";
                lines[index] = string.Join(",", oldParts);
                System.IO.File.WriteAllLines(path, lines);
            }

            return RedirectToPage();
        }

        private void LoadUsers()
        {
            if (!System.IO.File.Exists(path)) return;

            var lines = System.IO.File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 6)
                {
                    Users.Add(new AppUser
                    {
                        Username = parts[0],
                        Role = parts[5].Trim().ToLower() == "true" ? "Admin" : "User"
                    });
                }
            }
        }
    }
}
