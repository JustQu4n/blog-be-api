using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Comment;
using WebApplication1.Helpers;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/posts/{postId}/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    /// <summary>
    /// Get all comments for a post
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPostComments(int postId)
    {
        try
        {
            var comments = await _commentService.GetPostCommentsAsync(postId);
            return Ok(comments);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Add a comment to a post
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddComment(int postId, [FromBody] CreateCommentRequest request)
    {
        try
        {
            var userId = ClaimsHelper.GetUserId(User);
            if (userId == 0)
                return Unauthorized(new { message = "User not found in token" });

            var comment = await _commentService.AddCommentAsync(postId, userId, request);
            return CreatedAtAction(nameof(GetPostComments), new { postId }, comment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete a comment
    /// </summary>
    [HttpDelete("{commentId}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(int postId, int commentId)
    {
        try
        {
            var userId = ClaimsHelper.GetUserId(User);
            if (userId == 0)
                return Unauthorized(new { message = "User not found in token" });

            var result = await _commentService.DeleteCommentAsync(commentId, userId);
            if (!result)
                return NotFound(new { message = "Comment not found" });

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
