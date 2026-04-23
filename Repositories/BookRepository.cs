using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BookApi.Models;
using BookApi.Data;
using BookApi.Repositories;

/// <summary>
/// Repository class for managing book entities in the database.
/// </summary>
public class BookRepository : IBookRepository
{
    private readonly BookDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookRepository"/> class.
    /// </summary>
    /// <param name="context">The database context to be used by the repository.</param>
    public BookRepository(BookDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all books from the database asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of books.</returns>
    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _context.Books.ToListAsync();
    }

    /// <summary>
    /// Retrieves a book by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the book to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the book with the specified identifier.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when a book with the specified identifier is not found.</exception>
    public async Task<Book> GetBookByIdAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            throw new KeyNotFoundException($"Book with id {id} not found.");
        }
        return book;
    }

    /// <summary>
    /// Adds a new book to the database asynchronously.
    /// </summary>
    /// <param name="book">The book entity to add.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the added book entity.</returns>
    public async Task<Book> AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    /// <summary>
    /// Updates an existing book in the database asynchronously.
    /// </summary>
    /// <param name="book">The book entity to update.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated book entity.</returns>
    public async Task<Book> UpdateBookAsync(Book book)
    {
        _context.Entry(book).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return book;
    }

    /// <summary>
    /// Deletes a book from the database asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the book to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
