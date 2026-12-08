using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant1_Library;

[Table("authors")]
public class BookAuthor
{
    [Key]
    [Column("id")]
    public int AuthorId { get; set; }

    [Column("name")]
    public string FullName { get; set; } = string.Empty;

    [Column("country")]
    public string CountryName { get; set; } = string.Empty;

    public List<LibraryBook> WrittenBooks { get; set; } = new();
}

[Table("books")]
public class LibraryBook
{
    [Key]
    [Column("id")]
    public int BookId { get; set; }

    [Column("title")]
    public string BookTitle { get; set; } = string.Empty;

    [Column("author_id")]
    public int AuthorId { get; set; }

    [Column("year")]
    public short PublishYear { get; set; }

    [Column("price")]
    public decimal BookPrice { get; set; }

    [Column("genre")]
    public string GenreName { get; set; } = string.Empty;

    [ForeignKey(nameof(AuthorId))]
    public BookAuthor? Author { get; set; }

    public List<BookLoan> LoanHistory { get; set; } = new();
}

[Table("loans")]
public class BookLoan
{
    [Key]
    [Column("id")]
    public int LoanId { get; set; }

    [Column("book_id")]
    public int BookId { get; set; }

    [Column("reader")]
    public string ReaderName { get; set; } = string.Empty;

    [Column("loan_date")]
    public DateOnly IssuedDate { get; set; }

    [Column("return_date")]
    public DateOnly? ReturnedDate { get; set; }

    [ForeignKey(nameof(BookId))]
    public LibraryBook? Book { get; set; }
}

public class ArchiveDbSession : DbContext
{
    public DbSet<BookAuthor> Authors { get; set; }
    public DbSet<LibraryBook> Books { get; set; }
    public DbSet<BookLoan> Loans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=library_db;Username=postgres;Password=1234");
    }
}