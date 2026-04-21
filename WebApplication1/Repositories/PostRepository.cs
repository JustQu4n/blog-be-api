using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Helpers;
using WebApplication1.Models;

namespace WebApplication1.Repositories;

public interface IPostRepository
{
    Task<Post> GetByIdAsync(int id);
    Task<Post> CreateAsync(Post post);
    Task<Post> UpdateAsync(Post post);
    Task<bool> DeleteAsync(int id);
    Task<PaginatedResponse<Post>> GetAllAsync(int page, int pageSize, string searchTitle = null, string sortBy = "latest");
    Task<ICollection<Post>> GetByUserIdAsync(int userId);
}

public class PostRepository : IPostRepository
{
    private readonly BlogDbContext _context;

    public PostRepository(BlogDbContext context)
    {
        _context = context;
    }

    public async Task<Post> GetByIdAsync(int id)
    {
        return await _context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Post> CreateAsync(Post post)
    {
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return post;
    }

    public async Task<Post> UpdateAsync(Post post)
    {
        post.UpdatedAt = DateTime.UtcNow;
        _context.Posts.Update(post);
        await _context.SaveChangesAsync();
        return post;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return false;

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<PaginatedResponse<Post>> GetAllAsync(int page, int pageSize, string searchTitle = null, string sortBy = "latest")
    {
        var pagination = PaginationHelper.ValidatePaginationParams(page, pageSize);

        var query = _context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .AsQueryable();

        // Search by title
        if (!string.IsNullOrWhiteSpace(searchTitle))
        {
            query = query.Where(p => p.Title.Contains(searchTitle, StringComparison.OrdinalIgnoreCase));
        }

        // Sort
        query = sortBy.ToLower() switch
        {
            "latest" => query.OrderByDescending(p => p.CreatedAt),
            "oldest" => query.OrderBy(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var posts = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PaginatedResponse<Post>(posts, pagination.Page, pagination.PageSize, totalCount);
    }

    public async Task<ICollection<Post>> GetByUserIdAsync(int userId)
    {
        return await _context.Posts
            .Where(p => p.UserId == userId)
            .Include(p => p.Comments)
            .ToListAsync();
    }
}
