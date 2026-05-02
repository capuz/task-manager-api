using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniBlog.Core.Entities;
using MiniBlog.Core.Interfaces;

namespace MiniBlog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IBlogRepository _blogRepo;
    private readonly IBlobStorageService _blobService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<PostsController> _logger;

    public PostsController(
        IBlogRepository blogRepo,
        IBlobStorageService blobService,
        UserManager<ApplicationUser> userManager,
        ILogger<PostsController> logger)
    {
        _blogRepo = blogRepo;
        _blobService = blobService;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BlogPost>>> GetPosts([FromQuery] bool all = false)
    {
        _logger.LogInformation("Getting posts, all={All}", all);
        var posts = await _blogRepo.GetAllAsync(all && User.IsInRole("Admin"));
        return Ok(posts);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BlogPost>> GetPost(Guid id)
    {
        var post = await _blogRepo.GetByIdAsync(id);
        if (post == null) return NotFound();
        return Ok(post);
    }

    [HttpGet("by-slug/{slug}")]
    public async Task<ActionResult<BlogPost>> GetBySlug(string slug)
    {
        var post = await _blogRepo.GetBySlugAsync(slug);
        if (post == null) return NotFound();
        return Ok(post);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BlogPost>> Create([FromBody] CreatePostRequest request)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var post = new BlogPost
        {
            Title = request.Title,
            Slug = request.Slug,
            Summary = request.Summary,
            Content = request.Content,
            AuthorId = user.Id,
            AuthorName = user.DisplayName ?? user.UserName ?? "An\u00f3nimo",
            IsPublished = request.IsPublished
        };

        await _blogRepo.CreateAsync(post);
        _logger.LogInformation("Post created: {PostId}", post.Id);
        return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostRequest request)
    {
        var post = await _blogRepo.GetByIdAsync(id);
        if (post == null) return NotFound();

        post.Title = request.Title ?? post.Title;
        post.Slug = request.Slug ?? post.Slug;
        post.Summary = request.Summary ?? post.Summary;
        post.Content = request.Content ?? post.Content;
        post.IsPublished = request.IsPublished ?? post.IsPublished;

        await _blogRepo.UpdateAsync(post);
        _logger.LogInformation("Post updated: {PostId}", id);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _blogRepo.DeleteAsync(id);
        _logger.LogInformation("Post deleted: {PostId}", id);
        return NoContent();
    }

    [HttpPost("upload-image")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<string>> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file provided");

        using var stream = file.OpenReadStream();
        var url = await _blobService.UploadAsync(stream, file.FileName, file.ContentType);
        return Ok(new { url });
    }
}

public record CreatePostRequest(string Title, string Slug, string Content, string? Summary, bool IsPublished = true);
public record UpdatePostRequest(string? Title, string? Slug, string? Content, string? Summary, bool? IsPublished);
