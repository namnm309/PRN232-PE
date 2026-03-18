namespace q1_namnmse182871.Models;

public class Genre
{
    public int GenreId { get; set; }
    public string GenreName { get; set; } = string.Empty;
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
}

public class Author
{
    public int AuthorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}

public class BookAuthor
{
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}

public class BookCopy
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string Status { get; set; } = "Available";
    public Book? Book { get; set; }
    public ICollection<BorrowHistory> BorrowHistories { get; set; } = new List<BorrowHistory>();
}

public class Borrower
{
    public int BorrowerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public ICollection<BorrowHistory> BorrowHistories { get; set; } = new List<BorrowHistory>();
}

public class BorrowHistory
{
    public int BorrowId { get; set; }
    public int CopyId { get; set; }
    public int BorrowerId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public BookCopy? Copy { get; set; }
    public Borrower? Borrower { get; set; }
}
