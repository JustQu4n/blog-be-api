using WebApplication1.DTOs.User;
using WebApplication1.Repositories;

namespace WebApplication1.Services;

public interface IUserService
{
    Task<UserProfileDto> GetCurrentUserAsync(int userId);
}

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPostRepository _postRepository;

    public UserService(IUserRepository userRepository, IPostRepository postRepository)
    {
        _userRepository = userRepository;
        _postRepository = postRepository;
    }

    public async Task<UserProfileDto> GetCurrentUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        var posts = await _postRepository.GetByUserIdAsync(userId);

        return new UserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            PostCount = posts.Count
        };
    }
}
