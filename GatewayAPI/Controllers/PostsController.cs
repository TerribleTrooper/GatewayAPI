using Microsoft.AspNetCore.Mvc;
using GatewayAPI.Clients;
using GatewayAPI.Models;

namespace GatewayAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly JsonPlaceholderClient _client;

    public PostsController(JsonPlaceholderClient client)
    {
        _client = client;
    }

    [HttpGet]
    public async Task<IActionResult> GetPosts()
    {
        var posts = await _client.GetPostsAsync();

        if (posts == null)
        {
            return Problem(
                detail: "Failed to fetch posts",
                statusCode: 502);
        }

        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(int id)
    {
        var post = await _client.GetPostByIdAsync(id);

        if (post == null)
        {
            return NotFound();
        }

        return Ok(post);
    }
}