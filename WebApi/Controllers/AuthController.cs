using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.AuthDto;
namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AuthController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegusterDto regusterDto)
    {
        var user = new AppUser
        {
            Fullname = regusterDto.Fullname,
            UserName = regusterDto.UserName,
            PasswordHash = regusterDto.Password,
            Email = regusterDto.Email
        };

        var res = await _userManager.CreateAsync(user , regusterDto.Password);
        return res.Succeeded
        ? Ok("Пользователь создан!")
        : BadRequest(res.Errors);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(LOginDto lOginDto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            lOginDto.Email , lOginDto.Password , isPersistent : false , lockoutOnFailure : false);

        return result.Succeeded
        ? Ok("Вход выполнен!")
        : Unauthorized("Неверный логин или пароль");
    }
}
