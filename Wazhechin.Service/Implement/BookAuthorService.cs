using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class BookAuthorService(IUnitOfWork uof):IBookAuthorService
{
    private readonly IBookAuthorRepository _repo = uof.GetCustomRepository<IBookAuthorRepository>();

    /// <inheritdoc />
    public Task<Result<IEnumerable<BookAuthor>>> GetAllByAuthorIdAsync(int authorId)
        => _repo.GetAllByAuthorIdAsync(authorId);

    /// <inheritdoc />
    public Task<Result<IEnumerable<BookAuthor>>> GetAllByBookIdAsync(int bookId) => _repo.GetAllByBookIdAsync(bookId);
    
    /// <inheritdoc />
    public Task<Result<BookAuthor>> CreateAsync(BookAuthor entity)=> _repo.CreateAsync(entity);
   
    /// <inheritdoc />
    public Task<Result> UpdateAsync(BookAuthor entity)=> _repo.UpdateAsync(entity);
   
    /// <inheritdoc />
    public Task<Result> DeleteAsync(int bookId, int authorId)=> _repo.DeleteAsync(bookId, authorId);
}