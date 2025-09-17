using BusinessLayer.DTOs.Authentication.Login;

namespace BusinessLayer.Service.Interface;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
}