using EcoStepWeb.Business.DTOs;
using EcoStepWeb.Business.Mappers;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using EcoStepWeb.Data.Enumerations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IUserService
{
    Task<UserDto?> GetByUserNameAsync(string userName);
    Task<UserDto?> RegisterAsync(RegisterRequestDto dto);
    Task<bool> CheckPasswordAsync(string userName, string password);
}

public class UserService(AppDbContext context, UserMapper userMapper) : IUserService
{
    private readonly PasswordHasher<User> passwordHasher = new();

    public Task<UserDto?> GetByUserNameAsync(string userName)
        => userMapper.MapUsersToDtos(context.Users.Where(u => u.UserName == userName)).FirstOrDefaultAsync();

    public async Task<UserDto?> RegisterAsync(RegisterRequestDto dto)
    {
        if (await context.Users.AnyAsync(u => u.UserName == dto.UserName))
            return null;

        var newUser = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            UserName = dto.UserName,
            UserRole = UserRole.User
        };

        newUser.PasswordHash = passwordHasher.HashPassword(newUser, dto.Password);

        context.Users.Add(newUser);

        await context.SaveChangesAsync();

        var responseDto = userMapper.MapUserToDto(newUser);

        return responseDto;
    }

    public async Task<bool> CheckPasswordAsync(string userName, string password)
    {
        var targetUser = await context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

        if (targetUser is null)
            return false;

        var result = passwordHasher.VerifyHashedPassword(targetUser, targetUser.PasswordHash, password);

        return result != PasswordVerificationResult.Failed;
    }
}