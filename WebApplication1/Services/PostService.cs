using WebApplication1.DTOs.Post;
using WebApplication1.Helpers;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services;

public interface IPostService
{
    Task<PostDto> GetByIdAsync(int id);
    Task<PostDto> CreateAsync(int userId, CreatePostRequest request);
    Task<PostDto> UpdateAsync(int postId, int userId, UpdatePostRequest request);
    Task<bool> DeleteAsync(int postId, int userId);
    Task<PaginatedResponse<PostDto>> GetAllAsync(int page, int pageSize, string searchTitle = null, string sortBy = "latest");
}

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public PostService(IPostRepository postRepository, IUserRepository userRepository)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public async Task<PostDto> GetByIdAsync(int id)
    {
        var post = await _postRepository.GetByIdAsync(id);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        return MapToPostDto(post);
    }

    public async Task<PostDto> CreateAsync(int userId, CreatePostRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required");
        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Content is required");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        var post = new Post
        {
            Title = request.Title,
            Content = request.Content,
            UserId = userId
        };

        post = await _postRepository.CreateAsync(post);
        return MapToPostDto(post);
    }

    public async Task<PostDto> UpdateAsync(int postId, int userId, UpdatePostRequest request)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        if (post.UserId != userId)
            throw new UnauthorizedAccessException("You can only edit your own posts");

        post.Title = request.Title ?? post.Title;
        post.Content = request.Content ?? post.Content;

        post = await _postRepository.UpdateAsync(post);
        return MapToPostDto(post);
    }

    public async Task<bool> DeleteAsync(int postId, int userId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        if (post.UserId != userId)
            throw new UnauthorizedAccessException("You can only delete your own posts");

        return await _postRepository.DeleteAsync(postId);
    }

    public async Task<PaginatedResponse<PostDto>> GetAllAsync(int page, int pageSize, string searchTitle = null, string sortBy = "latest")
    {
        var result = await _postRepository.GetAllAsync(page, pageSize, searchTitle, sortBy);
        var postDtos = result.Data.Select(MapToPostDto).ToList();

        return new PaginatedResponse<PostDto>(postDtos, result.Page, result.PageSize, result.TotalCount);
    }

    private static PostDto MapToPostDto(Post post)
    {
        return new PostDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt,
            UserId = post.UserId,
            Username = post.User?.Username ?? "Unknown",
            CommentCount = post.Comments?.Count ?? 0
        };
    }
}
