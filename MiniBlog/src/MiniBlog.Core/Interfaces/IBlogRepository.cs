using MiniBlog.Core.Entities;

namespace MiniBlog.Core.Interfaces;

public interface IBlogRepository
{
    Task<IEnumerable<BlogPost>> GetAllAsync(bool includeUnpublished = false);
    Task<BlogPost?> GetByIdAsync(Guid id);
    Task<BlogPost?> GetBySlugAsync(string slug);
    Task<BlogPost> CreateAsync(BlogPost post);
    Task UpdateAsync(BlogPost post);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
