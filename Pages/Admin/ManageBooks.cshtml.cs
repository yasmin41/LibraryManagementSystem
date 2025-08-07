using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Pages.Admin
{
    public class ManageBooksModel : PageModel
    {
        public List<Book> Books { get; set; } = new List<Book>();

        [BindProperty]
        public Book NewBook { get; set; }

        [BindProperty]
        public int Id { get; set; } 

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public bool IsEditing { get; set; } = false;

        private readonly string path = Path.Combine(Directory.GetCurrentDirectory(), "books.txt");

        public void OnGet()
        {
            LoadBooks();
        }

        public IActionResult OnPostAdd()
        {
            LoadBooks();

            int newId = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
            NewBook.Id = newId;

            var newLine = $"{NewBook.Id},{NewBook.Title},{NewBook.Author},{NewBook.Status},{NewBook.Price}";
            System.IO.File.AppendAllText(path, newLine + "\n");

            SuccessMessage = "Book added successfully!";
            LoadBooks();

            return Page();
        }

        public IActionResult OnPostEdit()
        {
            LoadBooks();

            var book = Books.FirstOrDefault(b => b.Id == Id);
            if (book != null)
            {
                NewBook = book;
                IsEditing = true;
            }

            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            LoadBooks();

            var index = Books.FindIndex(b => b.Id == NewBook.Id);
            if (index >= 0)
            {
                Books[index] = NewBook;

                var lines = Books.Select(b =>
                    $"{b.Id},{b.Title},{b.Author},{b.Status},{b.Price}");
                System.IO.File.WriteAllLines(path, lines);

                SuccessMessage = "Book updated successfully!";
            }
            else
            {
                ErrorMessage = "Book not found!";
            }

            LoadBooks();
            return Page();
        }

        public IActionResult OnPostDelete()
        {
            LoadBooks();

            var bookToDelete = Books.FirstOrDefault(b => b.Id == Id);
            if (bookToDelete != null)
            {
                Books.Remove(bookToDelete);

                var lines = Books.Select(b =>
                    $"{b.Id},{b.Title},{b.Author},{b.Status},{b.Price}");
                System.IO.File.WriteAllLines(path, lines);

                SuccessMessage = "Book deleted successfully!";
            }
            else
            {
                ErrorMessage = "Book not found!";
            }

            LoadBooks();
            return Page();
        }

        private void LoadBooks()
        {
            Books = new List<Book>();

            if (!System.IO.File.Exists(path))
                return;

            var lines = System.IO.File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 5)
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