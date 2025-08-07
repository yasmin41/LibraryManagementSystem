using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibraryManagementSystem.Pages.UserDashboard
{
    public class UserDashboardModel : PageModel
    {
        public List<Book> Books { get; set; } = new();
        [BindProperty] public string SearchQuery { get; set; }
        private readonly string booksPath = Path.Combine(Directory.GetCurrentDirectory(), "books.txt");
        private readonly string borrowedPath = Path.Combine(Directory.GetCurrentDirectory(), "borrowed.txt");

        public string Username { get; set; }

        public void OnGet()
        {
            Username = HttpContext.Session.GetString("Username");
            LoadBooks();
        }
        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Home/Login"); 
        }

        public void OnPostSearch()
        {
            Username = HttpContext.Session.GetString("Username");
            LoadBooks();
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                Books = Books.Where(b => b.Title.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        public IActionResult OnPostBorrow(int id)
        {
            Username = HttpContext.Session.GetString("Username");
            System.IO.File.AppendAllText(borrowedPath, $"{id},{Username}\n");
            return RedirectToPage();
        }

        public IActionResult OnPostReturn(int id)
        {
            Username = HttpContext.Session.GetString("Username");
            var lines = System.IO.File.ReadAllLines(borrowedPath).ToList();
            lines.RemoveAll(l => l == $"{id},{Username}");
            System.IO.File.WriteAllLines(borrowedPath, lines);
            return RedirectToPage();
        }

        private void LoadBooks()
        {
            Books.Clear();

            if (!System.IO.File.Exists(booksPath)) return;

            var bookLines = System.IO.File.ReadAllLines(booksPath);
            var borrowedLines = new List<string>();

            if (System.IO.File.Exists(borrowedPath))
                borrowedLines = System.IO.File.ReadAllLines(borrowedPath).ToList();

            foreach (var line in bookLines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5)
                {
                    if (!int.TryParse(parts[0], out int id)) continue;

                    var title = parts[1];
                    var author = parts[2];
                    var status = parts[3];

                    decimal price = 0;
                    if (!decimal.TryParse(parts[4], out price))
                    {
                        price = 0; 
                    }

                    var borrowedBy = borrowedLines.Where(l => l.StartsWith(id + ","))
                                                  .Select(l => l.Split(',')[1])
                                                  .FirstOrDefault();

                    Books.Add(new Book
                    {
                        Id = id,
                        Title = title,
                        Author = author,
                        Status = status,
                        Price = price,
                        IsBorrowedByUser = borrowedBy == Username,
                        IsBorrowedByOther = !string.IsNullOrEmpty(borrowedBy) && borrowedBy != Username
                    });
                }
            }
        }

    }
}