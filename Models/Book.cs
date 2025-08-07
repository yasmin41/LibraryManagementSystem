namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Author { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
        public bool IsBorrowedByUser { get; set; } 
        public bool IsBorrowedByOther { get; set; } 
    }
}
