using BusinessLayer.DTOs.Authentication.Login;
using BusinessLayer.DTOs.Authentication.Register;

namespace BusinessLayer.Service.Interface;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
    Task RegisterStudentAsync(RegisterStudentRequest dto);
    Task RegisterParentAsync(RegisterParentRequest dto);
    Task RegisterTutorAsync(RegisterTutorRequest dto);
    Task<bool> IsEmailAvailableAsync(string email);
}