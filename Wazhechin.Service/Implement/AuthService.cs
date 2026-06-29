using System.Security.Cryptography;
using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUnitOfWork unitOfWork)
    {
        _userRepository = unitOfWork.GetCustomRepository<IUserRepository>();
    }
    public async Task EnsureAdminUserAsync()
    {
        int userCount = await _userRepository.UsersCountAsync();
        if (userCount == 0)
        {
            const string adminUsername = "admin";
            const string adminPassword = "admin"; 
            const string adminEmail = "admin@example.com";

            if (!await _userRepository.UserExistsAsync(adminUsername))
            {
                var (hash, salt) = PasswordHasher.HashPassword(adminPassword);

                var adminUser = new User
                {
                    UserName = adminUsername,
                    Password = hash,
                    PasswordSalt = salt,
                    Email = adminEmail,
                    Role = "Admin",
                    IsActive = true
                };

                await _userRepository.AddUserAsync(adminUser);
            }
        }
    }
    public async Task<Result> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return Result.Failure("نام کاربری یا رمز عبور نمی‌تواند خالی باشد.");

        var user = await _userRepository.GetUserByUsernameAsync(username);
        if (user == null)
            return Result.Failure("کاربر یافت نشد یا غیرفعال است.");

        if (!PasswordHasher.VerifyPassword(password, user.Password, user.PasswordSalt))
            return Result.Failure("رمز عبور نامعتبر است.");

        return Result.Success();
    }

    public async Task<Result> RegisterAsync(string username, string password, string email)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            return Result.Failure("نام کاربری، رمز عبور یا ایمیل نمی‌تواند خالی باشد.");

        if (await _userRepository.UserExistsAsync(username))
            return Result.Failure("کاربر با این نام کاربری قبلاً ثبت شده است.");

        var (hash, salt) = PasswordHasher.HashPassword(password);

        var newUser = new User
        {
            UserName = username,
            Password = hash,
            PasswordSalt = salt,
            Email = email,
            Role = "User",
            IsActive = true
        };

        return await _userRepository.AddUserAsync(newUser);
    }

    public async Task<int> UsersCountAsync() => await _userRepository.UsersCountAsync();

    public Task<Result> LogoutAsync()
    {
        return Task.FromResult(Result.Success());
    }
}

public static class PasswordHasher
{
    private const int SaltSize = 16; // 128 Bit
    private const int HashSize = 32; // 256 Bit
    private const int Iterations = 100000; // Repeat Count

    public static (string Hash, string Salt) HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(HashSize);

        //Convert to Base64 string for saving
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        // Convert to Base64 bytes
        byte[] hashBytes = Convert.FromBase64String(storedHash);
        byte[] saltBytes = Convert.FromBase64String(storedSalt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(HashSize);

        return CryptographicOperations.FixedTimeEquals(hash, hashBytes);
    }
}