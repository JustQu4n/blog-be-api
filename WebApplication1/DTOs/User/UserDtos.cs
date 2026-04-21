namespace WebApplication1.DTOs.User;

public class UserProfileDto
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PostCount { get; set; }
}
