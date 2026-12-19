using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Museum.Infrastructure.Models;
using Museum.REST.Models;

namespace Museum.REST.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]
public class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpPut("{email}/role")]
    public async Task<IActionResult> SetRole(string email, UserRoleDto dto)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return NotFound("Користувача не знайдено");
        if (!await _roleManager.RoleExistsAsync(dto.Role))
            return BadRequest("Такої ролі не існує");

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, dto.Role);
        return NoContent();
    }
}
