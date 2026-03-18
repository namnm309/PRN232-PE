using GivenAPIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GivenAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("/api/[controller]")]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            var booksQuery = _context.Books;

            return await booksQuery.ToListAsync();
        }

        // GET: api/books?authorId=1
        [Route("/api/[controller]/Author/{authorId}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks(int? authorId)
        {
            List<Book> booksQuery;

            if (authorId.HasValue && authorId.Value != 0)
            {
                booksQuery = await _context.Books
                .Where(b => b.BookAuthors.Any(a => a.AuthorId == authorId.Value))
                .ToListAsync();
            }
            else
                booksQuery = await _context.Books
                .ToListAsync();

            return booksQuery;
        }

        [HttpGet("{bookId}")]
        public async Task<ActionResult> GetBook(int bookId)
        {
            var book = await _context.Books.Where(b => b.BookId == bookId)
            .Select(b => new 
            {
                BookId = b.BookId,
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                BookAuthors = b.BookAuthors.Select(ba => new 
                {
                    ba.AuthorId,
                    ba.Author!.Name,
                    ba.Author!.BirthYear
                }).ToList()
            })
            .FirstOrDefaultAsync();

            if (book == null) return NotFound();
            return Ok(book);
        }

        
    }
}
