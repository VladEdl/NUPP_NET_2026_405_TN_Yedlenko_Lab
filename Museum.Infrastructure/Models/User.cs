using Microsoft.AspNetCore.Identity;

namespace Museum.Infrastructure.Models;

public class User : IdentityUser
{
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
