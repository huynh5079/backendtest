using BusinessLayer.DTOs.Authentication.Login;
using BusinessLayer.Helper;
using BusinessLayer.Service.Interface;
using DataLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Service;

public class AuthService : IAuthService
{
    private readonly TpeduContext _db;
    private readonly ITokenService _token;

    public AuthService(TpeduContext db, ITokenService token)
    {
        _db = db; 
        _token = token;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return null;

        var email = dto.Email.Trim();

        var user = await _db.Users
            .Include(u => u.Role)   // Role.RoleName là enum RoleEnum
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            return null;

        if (!HashPasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
            return null;

        var token = _token.CreateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            User = new LoggedInUserDto
            {
                Id = user.Id,        
                Username = user.UserName ?? user.Email,
                AvatarUrl = user.AvatarUrl
            }
        };
    }
}