using Microsoft.AspNetCore.Identity;

namespace Application.DTOs.AuthDto;

public class RegusterDto
{
    public string? Fullname { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
}
