using BusinessLayer.DTOs.API;
using BusinessLayer.DTOs.Authentication.Login;
using BusinessLayer.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TPEdu_API.Controllers;

[ApiController]
[Route("tpedu/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var res = await _authService.LoginAsync(dto);
        if (res == null)
            return Ok(ApiResponse<object>.Fail("thông tin không chính xác"));

        return Ok(ApiResponse<object>.Ok(
            new { token = res.Token, user = res.User },
            "đăng nhập thành công"
        ));
    }
}