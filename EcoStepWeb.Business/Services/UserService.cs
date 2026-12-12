using EcoStepWeb.Business.Dtos;
using EcoStepWeb.Business.Mappers;
using EcoStepWeb.Data;
using EcoStepWeb.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcoStepWeb.API.Services;

public interface IUserService
{
    Task<UserDto?> GetByUserNameAsync(string userName);
    Task<UserDto?> RegisterAsync(RegisterRequestDto dto);
    Task<bool> CheckPasswordAsync(string userName, string password);
    Task<UserDto?> ChangeNameAsync(string userName, UpdateUserRequestDto dto);
    Task<bool> ChangePasswordAsync(string userName, ChangePasswordRequestDto dto);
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
            UserName = dto.UserName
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

        if (targetUser == null)
            return false;

        var result = passwordHasher.VerifyHashedPassword(targetUser, targetUser.PasswordHash, password);

        return result != PasswordVerificationResult.Failed;
    }

    public async Task<UserDto?> ChangeNameAsync(string userName, UpdateUserRequestDto dto)
    {
        var targetUser = await context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

        if (targetUser == null)
            return null;

        targetUser.FirstName = dto.FirstName;
        targetUser.LastName = dto.LastName;

        await context.SaveChangesAsync();

        var responseDto = userMapper.MapUserToDto(targetUser);

        return responseDto;
    }

    public async Task<bool> ChangePasswordAsync(string userName, ChangePasswordRequestDto dto)
    {
        var targetUser = await context.Users.FirstOrDefaultAsync(u => u.UserName == userName);

        if (targetUser == null)
            return false;

        var result = passwordHasher.VerifyHashedPassword(targetUser, targetUser.PasswordHash, dto.OldPassword);

        if (result == PasswordVerificationResult.Failed)
            return false;

        targetUser.PasswordHash = passwordHasher.HashPassword(targetUser, dto.NewPassword);

        await context.SaveChangesAsync();

        return true;
    }
}
