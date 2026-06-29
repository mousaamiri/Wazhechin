using Wazhechin.Common;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByUsernameAsync(string username);
    Task<bool> UserExistsAsync(string username);
    Task<int> UsersCountAsync();
    Task<Result> AddUserAsync(User newUser);
}