using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace MiniBlog.Web.Controllers;

public class AuthController : Controller
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IHttpClientFactory httpFactory, ILogger<AuthController> logger)
    {
        _httpFactory = httpFactory;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.PostAsJsonAsync("api/auth/login", new
        {
            userName = model.UserName,
            password = model.Password,
            rememberMe = model.RememberMe
        });

        if (response.IsSuccessStatusCode)
        {
            var userData = await response.Content.ReadFromJsonAsync<JsonElement>();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userData.GetProperty("userName").GetString()!),
                new Claim(ClaimTypes.Email, userData.GetProperty("email").GetString()!),
                new Claim(ClaimTypes.NameIdentifier, userData.GetProperty("id").GetString()!)
            };

            if (userData.TryGetProperty("roles", out var roles))
            {
                foreach (var role in roles.EnumerateArray())
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.GetString()!));
                }
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            return Redirect(returnUrl ?? "/");
        }

        ModelState.AddModelError("", "Usuario o contrase\u00f1a incorrectos");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            userName = model.UserName,
            email = model.Email,
            password = model.Password,
            displayName = model.DisplayName
        });

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction("Login");
        }

        var errors = await response.Content.ReadAsStringAsync();
        ModelState.AddModelError("", $"Error al registrar: {errors}");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        var client = _httpFactory.CreateClient("ApiClient");
        await client.PostAsync("api/auth/logout", null);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}

public class LoginViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}
