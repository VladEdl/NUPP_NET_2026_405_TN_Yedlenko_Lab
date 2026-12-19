using System.ComponentModel.DataAnnotations;

namespace Museum.REST.Models;

public class UserRoleDto
{
    [Required]
    public string Role { get; set; } = "";
}
