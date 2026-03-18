using GivenAPIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GivenAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : Controller
    {
        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("/api/[controller]")]
        public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
        {
            var authorsQuery = _context.Authors;

            return await authorsQuery.ToListAsync();
        }

        [Route("/api/[controller]/Book/{bookId}")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAuthors(int? bookId)
        {
            List<Author> booksQuery;

            if (bookId.HasValue && bookId.Value != 0)
            {
                booksQuery = await _context.Authors
                .Where(b => b.BookAuthors.Any(a => a.BookId == bookId.Value))
                .ToListAsync();
            }
            else
                booksQuery = await _context.Authors
                .ToListAsync();

            return booksQuery;
        }

        [HttpGet("{authorId}")]
        public async Task<ActionResult> GetAuthor(int authorId)
        {
            var book = await _context.Authors.Where(b => b.AuthorId == authorId)
            .Select(b => new
            {
                b.AuthorId,
                b.Name,
                b.BirthYear,
                BookAuthors = b.BookAuthors.Select(ba => new
                {
                    ba.BookId,
                    ba.Book!.Title,
                    ba.Book!.PublicationYear
                }).ToList()
            })
            .FirstOrDefaultAsync();

            if (book == null) return NotFound();
            return Ok(book);
        }

        
    }
}
