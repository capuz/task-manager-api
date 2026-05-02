using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniBlog.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace MiniBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName,
            Email = request.Email,
            DisplayName = request.DisplayName ?? request.UserName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (result.Succeeded)
        {
            _logger.LogInformation("User registered: {UserName}", request.UserName);
            await _signInManager.SignInAsync(user, isPersistent: false);
            return Ok(new { user.Id, user.UserName, user.Email });
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.UserName)
                ?? await _userManager.FindByEmailAsync(request.UserName);

        if (user == null)
            return Unauthorized(new { message = "Usuario o contrase\u00f1a incorrectos" });

        var result = await _signInManager.PasswordSignInAsync(
            user, request.Password, request.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            _logger.LogInformation("User logged in: {UserName}", request.UserName);
            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new { user.Id, user.UserName, user.Email, user.DisplayName, Roles = roles });
        }

        return Unauthorized(new { message = "Usuario o contrase\u00f1a incorrectos" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok();
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new { user.Id, user.UserName, user.Email, user.DisplayName, Roles = roles });
    }
}

public record RegisterRequest(
    [Required] string UserName,
    [Required][EmailAddress] string Email,
    [Required] string Password,
    string? DisplayName);

public record LoginRequest(
    [Required] string UserName,
    [Required] string Password,
    bool RememberMe = false);
