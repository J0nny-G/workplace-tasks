using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using WorkplaceTasks.Api.Models;

namespace WorkplaceTasks.Api.Auth;

public interface IJwtTokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
}

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _cfg;
    private readonly UserManager<ApplicationUser> _userMgr;

    public JwtTokenService(IConfiguration cfg, UserManager<ApplicationUser> userMgr)
    {
        _cfg = cfg;
        _userMgr = userMgr;
    }

    public async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        var role = (await _userMgr.GetRolesAsync(user)).First();

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            _cfg["Jwt:Issuer"],
            _cfg["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
