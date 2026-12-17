using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
    {
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _config;
    public UsersController(UserManager<IdentityUser> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    public record RegisterDto(
    [property: Required(ErrorMessage = "Kullanıcı adı zorunludur."),
               StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalı.")] string Username,
    [property: Required(ErrorMessage = "E-posta zorunludur."),
               EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")] string Email,
    [property: Required(ErrorMessage = "Şifre zorunludur.")] string Password);

    public record LoginDto(
    [property: Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")] string Email,
    [property: Required(ErrorMessage = "Şifre zorunludur.")] string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new IdentityUser { UserName = dto.Username, Email = dto.Email };
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        await _userManager.AddToRoleAsync(user, "User");

        return Ok(new { user.Id, user.UserName, user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email) ?? await _userManager.FindByNameAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("E-posta veya şifre hatalı");

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expires) = CreateToken(user, roles);

        return Ok(new { token, expires, user.Id, user.UserName, user.Email, roles });
    }

    [Authorize(Policy = "ApiUser")]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
        UserName = User.Identity!.Name,
        Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
    });

    private(string Token, DateTime Expires) CreateToken(IdentityUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email ?? ""),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var jwt = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var expires = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpireMinutes"));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

}

