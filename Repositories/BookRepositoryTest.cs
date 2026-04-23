// FILE: BookRepositoryTests.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.EntityFrameworkCore;
using BookApi.Models;
using BookApi.Data;
using BookApi.Repositories;

public class BookRepositoryTests
{
    private readonly BookRepository _repository;
    private readonly BookDbContext _context;

    public BookRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<BookDbContext>()
            .UseInMemoryDatabase(databaseName: "BookDb")
            .Options;
        _context = new BookDbContext(options);
        _repository = new BookRepository(_context);
    }

    [Fact]
    public async Task GetAllBooksAsync_ReturnsAllBooks()
    {
        // Arrange
        var books = new List<Book> { new Book {  Title = "Test Book", Author = "Test Author", Language = "Test Language" } };
        await _context.Books.AddRangeAsync(books);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllBooksAsync();

        // Assert
        Assert.Equal(books, result);
    }

    [Fact]
    public async Task GetBookByIdAsync_ReturnsBook()
    {
        // Arrange
        var book = new Book { Title = "Test Book", Author="Test Author", Language="Test Language" };
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetBookByIdAsync(book.Id);

        // Assert
        Assert.Equal(book, result);
    }

    [Fact]
    public async Task GetBookByIdAsync_ThrowsKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _repository.GetBookByIdAsync(1));
    }

    [Fact]
    public async Task AddBookAsync_AddsBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author="Test Author", Language="Test Language" };

        // Act
        var result = await _repository.AddBookAsync(book);

        // Assert
        var addedBook = await _context.Books.FindAsync(1);
        Assert.Equal(book, addedBook);
        Assert.Equal(book, result);
    }

    [Fact]
    public async Task UpdateBookAsync_UpdatesBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author="Test Author", Language="Test Language" };
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        book.Title = "Updated Test Book";

        // Act
        var result = await _repository.UpdateBookAsync(book);

        // Assert
        var updatedBook = await _context.Books.FindAsync(1);
        Assert.Equal(book.Title, updatedBook.Title);
        Assert.Equal(book, result);
    }

    [Fact]
    public async Task DeleteBookAsync_DeletesBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author="Test Author", Language="Test Language" };
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteBookAsync(1);

        // Assert
        var deletedBook = await _context.Books.FindAsync(1);
        Assert.Null(deletedBook);
    }
}