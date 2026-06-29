using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Implementations;

public class UserRepository(WazhechinDbContext context) : IUserRepository
{
    public async Task<User?> GetUserByUsernameAsync(string username) 
        => await context.Users.FirstOrDefaultAsync(u => u.UserName == username);

    public async Task<bool> UserExistsAsync(string username) 
        => await context.Users.AnyAsync(u => u.UserName == username);

    public async Task<int> UsersCountAsync() 
        => await context.Users.CountAsync();

    public async Task<Result> AddUserAsync(User newUser)
    {
        try
        {
            await context.Users.AddAsync(newUser);
            await context.SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در افزودن کاربر: {ex.Message}");
        }
    }
}