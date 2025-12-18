using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkplaceTasks.Api.Auth;
using WorkplaceTasks.Api.Models;

namespace WorkplaceTasks.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly IJwtTokenService _jwt;

    public AuthController(UserManager<ApplicationUser> userMgr, IJwtTokenService jwt)
    {
        _userMgr = userMgr;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userMgr.FindByEmailAsync(dto.Email);
        if (user == null || !await _userMgr.CheckPasswordAsync(user, dto.Password))
            return Unauthorized();

        var token = await _jwt.CreateTokenAsync(user);
        var role = (await _userMgr.GetRolesAsync(user)).First();

        return Ok(new { token, role });
    }

    public record LoginDto(string Email, string Password);
}
