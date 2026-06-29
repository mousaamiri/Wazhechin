using Wazhechin.Common;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IBookAuthorRepository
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


    /// <summary>
    /// Saves all pending changes to the database.
    /// </summary>
    Task<Result> SaveChangesAsync();

    /// <summary>
    ///  Deletes all book-author relations by book ID.
    /// </summary>
    /// <param name="bookId"></param>
    /// <param name="newItems">  </param>
    /// <returns> A result indicating the success or failure of the operation. </returns>
    Task<Result> DeleteAllByBookIdAsync(int bookId, List<BookAuthor> newItems);

    /// <summary>
    ///  Deletes all book-author relations by author ID.
    /// </summary>
    /// <param name="authorId"></param>
    /// <param name="newItems"> ID of the author to delete relations for. </param>
    /// <returns> A result indicating the success or failure of the operation. </returns>
    Task<Result> DeleteAllByAuthorIdAsync(int authorId, List<BookAuthor> newItems);
}