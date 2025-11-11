using httpClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace httpClient.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly PostsService _postsService;
    private readonly PostsClient _postsClient;

    public PostsController(
        PostsService postsService,
        PostsClient postsClient)
    {
        _postsService = postsService;
        _postsClient = postsClient;
    }
    
    [HttpGet]
    [Route("v1")]
    public async Task<IActionResult> GetV1()
    {
        using var client = new HttpClient();

        var response = await client.GetAsync("https://jsonplaceholder.typicode.com/posts");
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, "Failed to retrieve posts");

        var content = await response.Content.ReadAsStringAsync();
        return Content(content, "application/json");
    }

    [HttpGet]
    [Route("v2")]
    public async Task<IActionResult> GetV2()
    {
        var content = await _postsService.GetPostsAsync();
        return Content(content, "application/json");
    }
    
    [HttpGet]
    [Route("v3")]
    public async Task<IActionResult> GetV3()
    {
        var content = await _postsService.GetNamedClientPostsAsync();
        return Content(content, "application/json");
    }
    
    [HttpGet]
    [Route("v4")]
    public async Task<IActionResult> GetV4()
    {
        var posts = await _postsClient.GetPostsAsync();
        return Ok(posts);
    }
    
    [HttpGet("v4/{id:int}")]
    public async Task<IActionResult> GetPostById(
        int id)
    {
        var post = await _postsClient.GetPostByIdAsync(id);
        if (post == null)
            return NotFound();

        return Ok(post);
    }

}