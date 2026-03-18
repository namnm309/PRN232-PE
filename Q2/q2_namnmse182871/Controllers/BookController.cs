using Microsoft.AspNetCore.Mvc;
using q2_namnmse182871.Models;
using q2_namnmse182871.Services;

namespace q2_namnmse182871.Controllers;

[Route("[controller]")]
public class BookController(GivenApiClient givenApiClient) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int? authorId)
    {
        var viewModel = new BookListPageViewModel
        {
            SelectedAuthorId = authorId
        };

        viewModel.Authors = await givenApiClient.GetAuthorsAsync();
        viewModel.Books = await givenApiClient.GetBooksByAuthorAsync(authorId);

        return View(viewModel);
    }

    [HttpGet("{bookId:int}")]
    public async Task<IActionResult> Details(int bookId)
    {
        var book = await givenApiClient.GetBookAsync(bookId);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }
}
