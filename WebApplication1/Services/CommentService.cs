using WebApplication1.DTOs.Comment;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(int postId, int userId, CreateCommentRequest request);
    Task<bool> DeleteCommentAsync(int commentId, int userId);
    Task<ICollection<CommentDto>> GetPostCommentsAsync(int postId);
}

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public CommentService(ICommentRepository commentRepository, IPostRepository postRepository, IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public async Task<CommentDto> AddCommentAsync(int postId, int userId, CreateCommentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Content is required");

        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        var comment = new Comment
        {
            Content = request.Content,
            PostId = postId,
            UserId = userId
        };

        comment = await _commentRepository.CreateAsync(comment);
        return MapToCommentDto(comment);
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);
        if (comment == null)
            throw new KeyNotFoundException("Comment not found");

        if (comment.UserId != userId)
            throw new UnauthorizedAccessException("You can only delete your own comments");

        return await _commentRepository.DeleteAsync(commentId);
    }

    public async Task<ICollection<CommentDto>> GetPostCommentsAsync(int postId)
    {
        var post = await _postRepository.GetByIdAsync(postId);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        var comments = await _commentRepository.GetByPostIdAsync(postId);
        return comments.Select(MapToCommentDto).ToList();
    }

    private static CommentDto MapToCommentDto(Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt,
            UserId = comment.UserId,
            Username = comment.User?.Username ?? "Unknown",
            PostId = comment.PostId
        };
    }
}
