namespace q2_namnmse182871.Models;

public class AuthorViewModel
{
    public int AuthorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
}

public class BookListItemViewModel
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public List<AuthorViewModel> Authors { get; set; } = [];
}

public class BookListPageViewModel
{
    public int? SelectedAuthorId { get; set; }
    public List<AuthorViewModel> Authors { get; set; } = [];
    public List<BookListItemViewModel> Books { get; set; } = [];
}

public class BookDetailViewModel
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public List<AuthorViewModel> Authors { get; set; } = [];
}
