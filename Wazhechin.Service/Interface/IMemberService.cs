using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Service.Base;

namespace Wazhechin.Service.Interface;

public interface IMemberService:IServiceBase<Member>
{
    Task<Result> LendBookAsync(int memberId, int bookId);
    Task<Result> ReturnBookAsync(int memberId, int bookId);
    Task<IEnumerable<Book>> GetAllBooksAsync(int memberId);
    Task<Result> HasActiveLoansAsync(int memberId);
}