using Microsoft.EntityFrameworkCore;
using q1_namnmse182871.Models;

namespace q1_namnmse182871.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<BorrowHistory> BorrowHistories => Set<BorrowHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(genre => genre.GenreId);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(book => book.BookId);
            entity.HasOne(book => book.Genre)
                .WithMany(genre => genre.Books)
                .HasForeignKey(book => book.GenreId);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.ToTable("Authors");
            entity.HasKey(author => author.AuthorId);
        });

        modelBuilder.Entity<BookAuthor>(entity =>
        {
            entity.ToTable("BookAuthors");
            entity.HasKey(bookAuthor => new { bookAuthor.BookId, bookAuthor.AuthorId });
            entity.HasOne(bookAuthor => bookAuthor.Book)
                .WithMany(book => book.BookAuthors)
                .HasForeignKey(bookAuthor => bookAuthor.BookId);
            entity.HasOne(bookAuthor => bookAuthor.Author)
                .WithMany(author => author.BookAuthors)
                .HasForeignKey(bookAuthor => bookAuthor.AuthorId);
        });

        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.ToTable("BookCopies");
            entity.HasKey(copy => copy.CopyId);
            entity.HasOne(copy => copy.Book)
                .WithMany(book => book.BookCopies)
                .HasForeignKey(copy => copy.BookId);
        });

        modelBuilder.Entity<Borrower>(entity =>
        {
            entity.ToTable("Borrowers");
            entity.HasKey(borrower => borrower.BorrowerId);
        });

        modelBuilder.Entity<BorrowHistory>(entity =>
        {
            entity.ToTable("BorrowHistory");
            entity.HasKey(history => history.BorrowId);
            entity.HasOne(history => history.Copy)
                .WithMany(copy => copy.BorrowHistories)
                .HasForeignKey(history => history.CopyId);
            entity.HasOne(history => history.Borrower)
                .WithMany(borrower => borrower.BorrowHistories)
                .HasForeignKey(history => history.BorrowerId);
        });
    }
}
