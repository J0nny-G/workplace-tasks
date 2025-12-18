using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkplaceTasks.Api.Models;
using WorkplaceTasks.Api.DTOs;


namespace WorkplaceTasks.Api.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly RoleManager<IdentityRole> _roleMgr;

    public AdminController(UserManager<ApplicationUser> userMgr, RoleManager<IdentityRole> roleMgr)
    {
        _userMgr = userMgr;
        _roleMgr = roleMgr;
    }

    // GET /admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        // Nota: UserManager.Users devolve IQueryable
        var users = _userMgr.Users.ToList();

        var result = new List<UserSummaryDto>();

        foreach (var u in users)
        {
            var roles = await _userMgr.GetRolesAsync(u);
            result.Add(new UserSummaryDto(u.Id, u.Email ?? "", roles.ToArray()));
        }

        return Ok(result);
    }

    public record SetUserRoleDto(string Role);

    // PUT /admin/users/{id}/role
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> SetUserRole([FromRoute] string id, [FromBody] SetUserRoleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Role))
            return BadRequest(new { message = "Role is required." });

        var normalizedRole = dto.Role.Trim().ToLowerInvariant();
        var allowed = new[] { "admin", "manager", "member" };
        if (!allowed.Contains(normalizedRole))
            return BadRequest(new { message = "Invalid role. Allowed: admin, manager, member." });

        var user = await _userMgr.FindByIdAsync(id);
        if (user is null) return NotFound(new { message = "User not found." });

        // Garantir que a role existe
        if (!await _roleMgr.RoleExistsAsync(normalizedRole))
            await _roleMgr.CreateAsync(new IdentityRole(normalizedRole));

        // Opcional: manter 1 role por user (simplifica RBAC)
        var currentRoles = await _userMgr.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removeRes = await _userMgr.RemoveFromRolesAsync(user, currentRoles);
            if (!removeRes.Succeeded)
                return StatusCode(500, new { message = "Failed to remove current roles.", errors = removeRes.Errors });
        }

        var addRes = await _userMgr.AddToRoleAsync(user, normalizedRole);
        if (!addRes.Succeeded)
            return StatusCode(500, new { message = "Failed to set role.", errors = addRes.Errors });

        return NoContent();
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var role = dto.Role.Trim().ToLowerInvariant();
        var allowed = new[] { "admin", "manager", "member" };
        if (!allowed.Contains(role))
            return BadRequest(new { message = "Invalid role." });

        if (await _userMgr.FindByEmailAsync(dto.Email) != null)
            return Conflict(new { message = "Email already exists." });

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = true
        };

        var res = await _userMgr.CreateAsync(user, dto.Password);
        if (!res.Succeeded)
            return BadRequest(new { errors = res.Errors.Select(e => e.Description) });

        await _userMgr.AddToRoleAsync(user, role);

        return Created("", new { userId = user.Id, email = user.Email, role });
    }


    public record UserSummaryDto(string Id, string Email, string[] Roles);
}
