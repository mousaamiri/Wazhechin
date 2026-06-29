using Wazhechin.Common;

namespace Wazhechin.Service.Interface;

public interface IAuthService
{
    Task EnsureAdminUserAsync();
    Task<Result> LoginAsync(string username, string password);
    Task<Result> RegisterAsync(string username, string password, string email);
    Task<int> UsersCountAsync();
    Task<Result> LogoutAsync();
}