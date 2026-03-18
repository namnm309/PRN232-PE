using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GivenAPIs.Models
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<BookAuthor>().HasKey(ba => new {ba.AuthorId, ba.BookId});

            // Seeding

            modelBuilder.Entity<Author>().HasData(
                new Author { AuthorId = 1, Name = "Nguyen Nhat Anh", BirthYear = 1955 },
                new Author { AuthorId = 2, Name = "Stephen Hawking", BirthYear = 1942 },
                new Author { AuthorId = 3, Name = "Agatha Christie", BirthYear = 1890 },
                new Author { AuthorId = 4, Name = "Dale Carnegie", BirthYear = 1888 },
                new Author { AuthorId = 5, Name = "Yuval Noah Harari", BirthYear = 1976 }
            );
            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "Blue Eyes", PublicationYear = 1990},
                new Book { BookId = 2, Title = "Promise of an Icon", PublicationYear = 1995},
                new Book { BookId = 3, Title = "Advice from a Physicist", PublicationYear = 2018},
                new Book { BookId = 4, Title = "A New Conscience", PublicationYear = 2015},
                new Book { BookId = 5, Title = "The Mysterious Woman", PublicationYear = 1930}
            );

            modelBuilder.Entity<BookAuthor>().HasData(
                new BookAuthor { BookId = 1, AuthorId = 1 },
                new BookAuthor { BookId = 1, AuthorId = 4 },
                new BookAuthor { BookId = 2, AuthorId = 1 },
                new BookAuthor { BookId = 2, AuthorId = 3 },
                new BookAuthor { BookId = 3, AuthorId = 2 },
                new BookAuthor { BookId = 4, AuthorId = 5 },
                new BookAuthor { BookId = 5, AuthorId = 3 }
            );
        }

    }
}
