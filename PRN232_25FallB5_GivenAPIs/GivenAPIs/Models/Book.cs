namespace GivenAPIs.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public int PublicationYear { get; set; }
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}
