using Microsoft.AspNetCore.Mvc;
using Application.DTOs.UserDto;
using Application.Interfaces;
using Application.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{
    private IUserService _userService = userService;

    [HttpPost("register")]
    public async Task<ApiResponse<bool>> Register(RegisterDto registerDto)
    {
        var res = await _userService.Register(registerDto);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost("login")]
    public async Task<ApiResponse<LoginResponse>> Login(LoginDto loginDto)
    {
        var res = await _userService.Login(loginDto);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}