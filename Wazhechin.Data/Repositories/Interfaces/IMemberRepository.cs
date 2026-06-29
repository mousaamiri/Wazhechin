using System.Linq.Expressions;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IMemberRepository : IBaseRepository<Member>
{
    Task<List<Book>> GetAllBooksAsync(int memberId);
    Task<Result> LendBookAsync(int memberId, int bookId);
    Task<Result> ReturnBookAsync(int memberId, int bookId);
    Task<Result> HasActiveLoansAsync(int memberId);
}