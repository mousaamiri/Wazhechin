using Wazhechin.Common;
using Wazhechin.Model;

namespace Wazhechin.Service.Interface;

public interface IBookAuthorService
{
    /// <summary>
    /// Gets all book-author relations for a specific author.
    /// </summary>
    Task<Result<IEnumerable<BookAuthor>>> GetAllByAuthorIdAsync(int authorId);

    /// <summary>
    /// Gets all book-author relations for a specific book.
    /// </summary>
    Task<Result<IEnumerable<BookAuthor>>> GetAllByBookIdAsync(int bookId);

    /// <summary>
    /// Creates a new book-author relation.
    /// </summary>
    Task<Result<BookAuthor>> CreateAsync(BookAuthor entity);

    /// <summary>
    /// Updates an existing book-author relation.
    /// </summary>
    Task<Result> UpdateAsync(BookAuthor entity);

    /// <summary>
    /// Deletes a book-author relation by its Book ID and Author ID.
    /// </summary>
    /// <param name="bookId">ID of the book</param>
    /// <param name="authorId">ID of the author</param>
    Task<Result> DeleteAsync(int bookId, int authorId);

}