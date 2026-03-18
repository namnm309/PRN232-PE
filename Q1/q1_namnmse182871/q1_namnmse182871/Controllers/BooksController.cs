using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using q1_namnmse182871.Data;
using q1_namnmse182871.Dtos;

namespace q1_namnmse182871.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json", "application/xml")]
public class BooksController(LibraryContext context) : ControllerBase
{
    [HttpGet("books")]
    public async Task<ActionResult<IEnumerable<BookSummaryDto>>> GetBooks()
    {
        var books = await BuildBookSummaryQuery()
            .OrderBy(book => book.BookId)
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("paginationbooks")]
    public async Task<ActionResult<PagedBooksResponseDto>> GetPaginationBooks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest("page and pageSize must be greater than 0.");
        }

        var query = BuildBookSummaryQuery().OrderBy(book => book.BookId);
        var totalBooks = await query.CountAsync();
        var totalPages = totalBooks == 0 ? 0 : (int)Math.Ceiling(totalBooks / (double)pageSize);

        var books = totalBooks == 0 || page > totalPages
            ? []
            : await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        return Ok(new PagedBooksResponseDto
        {
            Books = books,
            Pagination = new PaginationMetadataDto
            {
                TotalBooks = totalBooks,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize
            }
        });
    }

    private IQueryable<BookSummaryDto> BuildBookSummaryQuery()
    {
        return context.Books
            .AsNoTracking()
            .Select(book => new BookSummaryDto
            {
                BookId = book.BookId,
                Title = book.Title,
                PublicationYear = book.PublicationYear,
                AvailableCopies = book.BookCopies.Count(copy =>
                    !copy.BorrowHistories.Any(history => history.ReturnDate == null))
            });
    }
}
