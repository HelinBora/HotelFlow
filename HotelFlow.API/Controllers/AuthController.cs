using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HotelFlow.API.DTOs;
using HotelFlow.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace HotelFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null ||
            !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthorized(new
            {
                message = "E-posta veya parola hatalı."
            });
        }

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName)
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var keyText = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT anahtarı eksik.");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(keyText));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var expirationMinutes =
            _configuration.GetValue<int>("Jwt:ExpirationMinutes", 60);

        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return Ok(new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(token),
            tokenType = "Bearer",
            expiresAt,
            user = new
            {
                user.Id,
                user.FullName,
                user.Email,
                roles
            }
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff(
        CreateStaffRequest request)
    {
        var allowedRoles = new[] { "Reception", "Housekeeping" };

        if (!allowedRoles.Contains(
                request.Role,
                StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Rol Reception veya Housekeeping olmalıdır."
            });
        }

        var normalizedRole = allowedRoles.First(
            role => role.Equals(
                request.Role,
                StringComparison.OrdinalIgnoreCase));

        var existingUser =
            await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return Conflict(new
            {
                message = "Bu e-posta adresi zaten kayıtlı."
            });
        }

        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FullName = request.FullName.Trim(),
            EmailConfirmed = true
        };

        var createResult =
            await _userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            return BadRequest(new
            {
                errors = createResult.Errors.Select(
                    error => error.Description)
            });
        }

        var roleResult =
            await _userManager.AddToRoleAsync(user, normalizedRole);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            return StatusCode(500, new
            {
                message = "Personel rolü atanamadı."
            });
        }

        return Created(
            $"/api/auth/staff/{user.Id}",
            new
            {
                user.Id,
                user.FullName,
                user.Email,
                role = normalizedRole
            });
    }

    [Authorize]
[HttpGet("me")]
public async Task<IActionResult> Me()
{
    var user = await _userManager.GetUserAsync(User);

    if (user is null)
    {
        return Unauthorized();
    }

    var roles = await _userManager.GetRolesAsync(user);

    return Ok(new
    {
        userId = user.Id,
        name = user.FullName,
        email = user.Email,
        roles
    });
}
}