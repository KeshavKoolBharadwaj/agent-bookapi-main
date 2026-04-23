using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookApi.Models;
using BookApi.Repositories;

namespace BookApi.Controllers;

/// <summary>
/// Controller for managing books in the Book API.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookRepository _bookRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookController"/> class.
    /// </summary>
    /// <param name="bookRepository">The book repository.</param>
    public BookController(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    /// <summary>
    /// Gets all books.
    /// </summary>
    /// <returns>A list of books.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        var books = await _bookRepository.GetAllBooksAsync();
        return Ok(books);
    }

    /// <summary>
    /// Gets a book by its identifier.
    /// </summary>
    /// <param name="id">The book identifier.</param>
    /// <returns>The book with the specified identifier.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBookById(int id)
    {
        var book = await _bookRepository.GetBookByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }

    /// <summary>
    /// Creates a new book.
    /// </summary>
    /// <param name="book">The book to create.</param>
    /// <returns>The created book.</returns>
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(Book book)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        await _bookRepository.AddBookAsync(book);
        return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
    }

    /// <summary>
    /// Updates an existing book.
    /// </summary>
    /// <param name="id">The identifier of the book to update.</param>
    /// <param name="book">The updated book.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, Book book)
    {
        if (id != book.Id)
        {
            return BadRequest("The provided ID does not match the book ID.");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        await _bookRepository.UpdateBookAsync(book);
        return NoContent();
    }

    /// <summary>
    /// Deletes a book by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the book to delete.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _bookRepository.GetBookByIdAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        await _bookRepository.DeleteBookAsync(id);
        return NoContent();
    }
}
