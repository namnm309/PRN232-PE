using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using q2_namnmse182871.Models;

namespace q2_namnmse182871.Services;

public class GivenApiClient(HttpClient httpClient, IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string baseUrl = configuration["GivenAPIBaseUrl"]
        ?? throw new InvalidOperationException("Missing GivenAPIBaseUrl configuration.");

    public async Task<List<AuthorViewModel>> GetAuthorsAsync()
    {
        var url = baseUrl + "/api/authors";
        var authors = await httpClient.GetFromJsonAsync<List<ApiAuthorDto>>(url, JsonOptions) ?? [];

        return authors
            .OrderBy(author => author.AuthorId)
            .Select(MapAuthor)
            .ToList();
    }

    public async Task<List<BookListItemViewModel>> GetBooksByAuthorAsync(int? authorId)
    {
        var resolvedAuthorId = authorId.GetValueOrDefault();
        var url = baseUrl + "/api/books/author/" + resolvedAuthorId;
        var books = await httpClient.GetFromJsonAsync<List<ApiBookListDto>>(url, JsonOptions) ?? [];

        var result = new List<BookListItemViewModel>();
        foreach (var book in books.OrderBy(book => book.BookId))
        {
            result.Add(new BookListItemViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                PublicationYear = book.PublicationYear,
                Authors = await GetAuthorsByBookAsync(book.BookId)
            });
        }

        return result;
    }

    public async Task<BookDetailViewModel?> GetBookAsync(int bookId)
    {
        var url = baseUrl + "/api/books/" + bookId;
        using var response = await httpClient.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var book = await response.Content.ReadFromJsonAsync<ApiBookDetailDto>(JsonOptions);
        if (book is null)
        {
            return null;
        }

        return new BookDetailViewModel
        {
            BookId = book.BookId,
            Title = book.Title,
            PublicationYear = book.PublicationYear,
            Authors = book.BookAuthors
                .OrderBy(author => author.AuthorId)
                .Select(author => new AuthorViewModel
                {
                    AuthorId = author.AuthorId,
                    Name = author.Name,
                    BirthYear = author.BirthYear
                })
                .ToList()
        };
    }

    private async Task<List<AuthorViewModel>> GetAuthorsByBookAsync(int bookId)
    {
        var url = baseUrl + "/api/authors/book/" + bookId;
        var authors = await httpClient.GetFromJsonAsync<List<ApiAuthorDto>>(url, JsonOptions) ?? [];

        return authors
            .OrderBy(author => author.AuthorId)
            .Select(MapAuthor)
            .ToList();
    }

    private static AuthorViewModel MapAuthor(ApiAuthorDto author)
    {
        return new AuthorViewModel
        {
            AuthorId = author.AuthorId,
            Name = author.Name,
            BirthYear = author.BirthYear
        };
    }
}

internal class ApiBookListDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
}

internal class ApiAuthorDto
{
    public int AuthorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
}

internal class ApiBookDetailDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public List<ApiBookDetailAuthorDto> BookAuthors { get; set; } = [];
}

internal class ApiBookDetailAuthorDto
{
    public int AuthorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
}
