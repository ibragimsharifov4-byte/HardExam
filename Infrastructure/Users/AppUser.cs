using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Users;

public class AppUser : IdentityUser
{
    public string? Fullname { get; set; }
}
