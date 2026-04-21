namespace WebApplication1.DTOs.Comment;

public class CreateCommentRequest
{
    public string Content { get; set; }
}

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; }
    public int PostId { get; set; }
}
