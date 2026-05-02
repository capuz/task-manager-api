using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Entities;
using MiniBlog.Core.Interfaces;
using MiniBlog.Infrastructure.Data;

namespace MiniBlog.Infrastructure.Repositories;

public class BlogRepository : IBlogRepository
{
    private readonly ApplicationDbContext _context;

    public BlogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BlogPost>> GetAllAsync(bool includeUnpublished = false)
    {
        var query = _context.BlogPosts.AsNoTracking().AsQueryable();
        if (!includeUnpublished)
            query = query.Where(p => p.IsPublished);
        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<BlogPost?> GetByIdAsync(Guid id)
    {
        return await _context.BlogPosts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<BlogPost?> GetBySlugAsync(string slug)
    {
        return await _context.BlogPosts.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);
    }

    public async Task<BlogPost> CreateAsync(BlogPost post)
    {
        _context.BlogPosts.Add(post);
        await _context.SaveChangesAsync();
        return post;
    }

    public async Task UpdateAsync(BlogPost post)
    {
        post.UpdatedAt = DateTime.UtcNow;
        _context.BlogPosts.Update(post);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var post = await _context.BlogPosts.FindAsync(id);
        if (post != null)
        {
            post.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.BlogPosts.AnyAsync(p => p.Id == id);
    }
}
