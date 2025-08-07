using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Pages.Guest
{
    public class GuestDashboardModel : PageModel
    {
        public List<Book> Books { get; set; } = new();
        [BindProperty] public string SearchQuery { get; set; }

        private readonly string path = Path.Combine(Directory.GetCurrentDirectory(), "books.txt");

        public void OnGet()
        {
            LoadBooks();
        }

        public void OnPost()
        {
            LoadBooks();
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                Books = Books.FindAll(b => b.Title.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase));
            }
        }

        private void LoadBooks()
        {
            if (!System.IO.File.Exists(path)) return;

            var lines = System.IO.File.ReadAllLines(path);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5)
                {
                    Books.Add(new Book
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        Status = parts[3],
                        Price = decimal.Parse(parts[4])
                    });
                }
            }
        }
    }
}

