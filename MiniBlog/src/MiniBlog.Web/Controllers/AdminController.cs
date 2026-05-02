using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiniBlog.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IHttpClientFactory httpFactory, ILogger<AdminController> logger)
    {
        _httpFactory = httpFactory;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.GetAsync("api/posts?all=true");
        var posts = await response.Content.ReadFromJsonAsync<List<AdminPostViewModel>>();
        return View(posts ?? new List<AdminPostViewModel>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePostViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.PostAsJsonAsync("api/posts", new
        {
            title = model.Title,
            slug = model.Slug,
            content = model.Content,
            summary = model.Summary,
            isPublished = model.IsPublished
        });

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Error al crear el post");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.GetAsync($"api/posts/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var post = await response.Content.ReadFromJsonAsync<AdminPostViewModel>();
        if (post == null) return NotFound();

        return View(new EditPostViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Slug = post.Slug,
            Content = post.Content,
            Summary = post.Summary,
            IsPublished = post.IsPublished
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, EditPostViewModel model)
    {
        var client = _httpFactory.CreateClient("ApiClient");
        var response = await client.PutAsJsonAsync($"api/posts/{id}", new
        {
            title = model.Title,
            slug = model.Slug,
            content = model.Content,
            summary = model.Summary,
            isPublished = model.IsPublished
        });

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Error al actualizar el post");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var client = _httpFactory.CreateClient("ApiClient");
        await client.DeleteAsync($"api/posts/{id}");
        return RedirectToAction("Index");
    }
}

public class AdminPostViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreatePostViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public bool IsPublished { get; set; } = true;
}

public class EditPostViewModel : CreatePostViewModel
{
    public Guid Id { get; set; }
}
