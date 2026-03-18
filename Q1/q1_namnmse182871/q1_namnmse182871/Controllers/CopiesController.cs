using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using q1_namnmse182871.Data;
using q1_namnmse182871.Dtos;
using q1_namnmse182871.Models;

namespace q1_namnmse182871.Controllers;

[ApiController]
[Route("api/copies")]
[Produces("application/json", "application/xml")]
public class CopiesController(LibraryContext context) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CopyResponseDto>> CreateCopy([FromBody] CreateCopyRequestDto request)
    {
        var bookExists = await context.Books.AnyAsync(book => book.BookId == request.BookId);
        if (!bookExists)
        {
            return NotFound();
        }

        var copy = new BookCopy
        {
            BookId = request.BookId,
            Status = "Available"
        };

        context.BookCopies.Add(copy);
        await context.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, new CopyResponseDto
        {
            CopyId = copy.CopyId,
            BookId = copy.BookId
        });
    }

    [HttpDelete("{copyId:int}")]
    public async Task<IActionResult> DeleteCopy(int copyId)
    {
        var copy = await context.BookCopies.FirstOrDefaultAsync(bookCopy => bookCopy.CopyId == copyId);
        if (copy is null)
        {
            return NotFound("No copy found with provided CopyId");
        }

        var isCurrentlyBorrowed = await context.BorrowHistories
            .AnyAsync(history => history.CopyId == copyId && history.ReturnDate == null);

        if (isCurrentlyBorrowed)
        {
            return BadRequest("Cannot delete a copy that is currently borrowed.");
        }

        context.BookCopies.Remove(copy);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
