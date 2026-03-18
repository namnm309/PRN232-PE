namespace q1_namnmse182871.Dtos;

public class BookSummaryDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int AvailableCopies { get; set; }
}

public class PaginationMetadataDto
{
    public int TotalBooks { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
}

public class PagedBooksResponseDto
{
    // Danh sách sách, tương ứng với field "books" trong ví dụ đề bài
    public List<BookSummaryDto> Books { get; set; } = [];

    // Thông tin phân trang, tương ứng với field "pagination"
    public PaginationMetadataDto Pagination { get; set; } = new();
}
