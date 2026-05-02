using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MiniBlog.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHttpClientFactory _httpFactory;
    private readonly string _apiUrl;

    public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _logger = logger;
        _httpFactory = httpFactory;
        _apiUrl = config["ApiUrl"] ?? "http://localhost:5000";
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var client = _httpFactory.CreateClient("ApiClient");
            var response = await client.GetAsync("api/posts");
            if (response.IsSuccessStatusCode)
            {
                var posts = await response.Content.ReadFromJsonAsync<List<PostViewModel>>();
                return View(posts ?? new List<PostViewModel>());
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching posts");
        }
        return View(new List<PostViewModel>());
    }

    public async Task<IActionResult> Post(string slug)
    {
        try
        {
            var client = _httpFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"api/posts/by-slug/{slug}");
            if (response.IsSuccessStatusCode)
            {
                var post = await response.Content.ReadFromJsonAsync<PostViewModel>();
                if (post != null) return View(post);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching post {Slug}", slug);
        }
        return NotFound();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class PostViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? FeaturedImageUrl { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
