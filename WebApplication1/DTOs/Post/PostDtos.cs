namespace WebApplication1.DTOs.Post;

public class CreatePostRequest
{
    public string Title { get; set; }
    public string Content { get; set; }
}

public class UpdatePostRequest
{
    public string Title { get; set; }
    public string Content { get; set; }
}

public class PostDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; }
    public int CommentCount { get; set; }
}
