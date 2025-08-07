using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic; //use List
using System.IO; //To handle files (read and write)
using System.Linq; //To access FirstOrDefault, Select, and other LINQ 
using LibraryManagementSystem.Models;


namespace LibraryManagementSystem.Pages.Admin
{
    public class EditBookModel : PageModel
    {
        [BindProperty]
        public Book Book { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        private readonly string path = Path.Combine(Directory.GetCurrentDirectory(), "books.txt"); //the path of the books file

        public IActionResult OnGet(int id)
        {
            if (!System.IO.File.Exists(path)) //Make sure the file exists
            {
                ErrorMessage = "Books file not found!";
                return RedirectToPage("/Admin/ManageBooks");
            }

                        var books = LoadBooks(); // Download all books
                        var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                ErrorMessage = "Book not found!";
                return RedirectToPage("/Admin/ManageBooks");
            }

            Book = book;
            return Page();
        }

        public IActionResult OnPost()  //Implemented when the user clicks 'Save Modifications' in the form
        {
            var books = LoadBooks();

            var index = books.FindIndex(b => b.Id == Book.Id);

            if (index >= 0)
            {
                books[index] = Book;

                var lines = books.Select(b =>
                    $"{b.Id},{b.Title},{b.Author},{b.Status},{b.Price}"); //Convert each book to line text

                System.IO.File.WriteAllLines(path, lines);

                SuccessMessage = "Book updated successfully!";
                return RedirectToPage("/Admin/ManageBooks");
            }

            ErrorMessage = "Book not found!";
            return Page();
        }

        private List<Book> LoadBooks()
        {
            var books = new List<Book>();

            if (!System.IO.File.Exists(path))
                return books;

            var lines = System.IO.File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 5)
                {
                    books.Add(new Book
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        Status = parts[3],
                        Price = decimal.Parse(parts[4])
                    });
                }
            }

            return books;
        }
    }
}