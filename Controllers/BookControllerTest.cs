// FILE: BookControllerTests.cs
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using BookApi.Repositories;
using BookApi.Models;

namespace BookApi.Controllers;

public class BookControllerTests
{
    private readonly Mock<IBookRepository> _mockRepo;
    private readonly BookController _controller;

    public BookControllerTests()
    {
        _mockRepo = new Mock<IBookRepository>();
        _controller = new BookController(_mockRepo.Object);
    }

    [Fact]
    public async Task GetBooks_ReturnsOkResult_WithListOfBooks()
    {
        // Arrange
        var books = new List<Book> { new Book { Id = 1, Title = "Test Book", Author = "Test Author", Language = "Test Language" } };
        _mockRepo.Setup(repo => repo.GetAllBooksAsync()).ReturnsAsync(books);

        // Act
        var result = await _controller.GetBooks();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnBooks = Assert.IsType<List<Book>>(okResult.Value);
        Assert.Equal(books, returnBooks);
    }

    [Fact]
    public async Task GetBookById_ReturnsOkResult_WithBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author = "Test Author", Language = "Test Language" };
        _mockRepo.Setup(repo => repo.GetBookByIdAsync(1)).ReturnsAsync(book);

        // Act
        var result = await _controller.GetBookById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnBook = Assert.IsType<Book>(okResult.Value);
        Assert.Equal(book, returnBook);
    }

    [Fact]
    public async Task GetBookById_ReturnsNotFound_WhenBookNotExists()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetBookByIdAsync(1)).ReturnsAsync((Book)null);

        // Act
        var result = await _controller.GetBookById(1);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateBook_ReturnsCreatedAtAction_WithBook()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author = "Test Author", Language = "Test Language" };
        _mockRepo.Setup(repo => repo.AddBookAsync(book)).ReturnsAsync(book);

        // Act
        var result = await _controller.CreateBook(book);

        // Assert
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnBook = Assert.IsType<Book>(createdAtActionResult.Value);
        Assert.Equal(book, returnBook);
    }

    [Fact]
    public async Task UpdateBook_ReturnsNoContent()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author = "Test Author", Language = "Test Language" };
        _mockRepo.Setup(repo => repo.UpdateBookAsync(book)).ReturnsAsync(book);

        // Act
        var result = await _controller.UpdateBook(1, book);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteBook_ReturnsNoContent()
    {
        // Arrange
        var book = new Book { Id = 1, Title = "Test Book", Author = "Test Author", Language = "Test Language" };
        _mockRepo.Setup(repo => repo.GetBookByIdAsync(1)).ReturnsAsync(book);
        _mockRepo.Setup(repo => repo.DeleteBookAsync(1)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteBook(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteBook_ReturnsNotFound_WhenBookNotExists()
    {
        // Arrange
        _mockRepo.Setup(repo => repo.GetBookByIdAsync(1)).ReturnsAsync((Book)null);

        // Act
        var result = await _controller.DeleteBook(1);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}