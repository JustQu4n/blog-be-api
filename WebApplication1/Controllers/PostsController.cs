using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Post;
using WebApplication1.Helpers;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    /// <summary>
    /// Get all posts with pagination and search
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, 
        [FromQuery] string search = null, [FromQuery] string sortBy = "latest")
    {
        var result = await _postService.GetAllAsync(page, pageSize, search, sortBy);
        return Ok(result);
    }

    /// <summary>
    /// Get post by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var post = await _postService.GetByIdAsync(id);
            return Ok(post);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Create a new post
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreatePostRequest request)
    {
        try
        {
            var userId = ClaimsHelper.GetUserId(User);
            if (userId == 0)
                return Unauthorized(new { message = "User not found in token" });

            var post = await _postService.CreateAsync(userId, request);
            return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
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
    /// Update a post
    /// </summary>
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePostRequest request)
    {
        try
        {
            var userId = ClaimsHelper.GetUserId(User);
            if (userId == 0)
                return Unauthorized(new { message = "User not found in token" });

            var post = await _postService.UpdateAsync(id, userId, request);
            return Ok(post);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Delete a post
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var userId = ClaimsHelper.GetUserId(User);
            if (userId == 0)
                return Unauthorized(new { message = "User not found in token" });

            var result = await _postService.DeleteAsync(id, userId);
            if (!result)
                return NotFound(new { message = "Post not found" });

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }
}
