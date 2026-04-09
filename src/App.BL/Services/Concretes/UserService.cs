using System.Data;
using App.BL.DTOs;
using App.BL.Services.Abstracts;
using App.Core.Entities;
using App.Core.Entities.Common;
using App.Core.Enums;
using App.DAL.Repositories.Abstracts;
using BCrypt.Net;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }

    // ✅ REGISTER
    public async Task RegisterAsync(RegisterDto dto)
    {
        // Username yoxla
        var existUser = await _repo.GetByUsernameAsync(dto.Username);
        if (existUser != null)
            throw new Exception("Username already exists");

        // Email yoxla
        var existEmail = await _repo.GetByEmailAsync(dto.Email);
        if (existEmail != null)
            throw new Exception("Email already exists");

        var users = await _repo.GetAllAsync();

        User user = new User()
        {
            Email = dto.Email,
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
           

            Role = users.Count == 0 ? UserRole.Admin : UserRole.User
        };

        try
        {
            await _repo.AddAsync(user);
        }
        catch (Exception ex)
        {
            // REAL DB ERROR-u göstərir
            throw new Exception(ex.InnerException?.Message ?? ex.Message);
        }
    }

    // ✅ LOGIN
    public async Task<User> LoginAsync(LoginDto dto)
    {
        var user = await _repo.GetByUsernameAsync(dto.Username);

        if (user == null)
            throw new Exception("User not found");

        bool check = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

        if (!check)
            throw new Exception("Wrong password");

        return user;
    }

    // ✅ UPDATE
    public async Task UpdateAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await _repo.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        // Username dəyişmək istəyirsə
        if (!string.IsNullOrWhiteSpace(dto.Username))
        {
            var existUser = await _repo.GetByUsernameAsync(dto.Username);

            if (existUser != null && existUser.Id != userId)
                throw new Exception("Username already exists");

            user.Username = dto.Username;
        }

        // Password dəyişmək istəyirsə
        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }

        try
        {
            await _repo.UpdateAsync(user);
        }
        catch (Exception ex)
        {
            throw new Exception(ex.InnerException?.Message ?? ex.Message);
        } }

        public async Task DeleteAsync(Guid id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            throw new Exception("User not found");

        await _repo.DeleteAsync(user);
    }
}
    
