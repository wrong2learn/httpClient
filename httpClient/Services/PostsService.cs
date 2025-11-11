namespace httpClient.Services;

public class PostsService
{
    private readonly IHttpClientFactory _factory;

    public PostsService(
        IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<string> GetPostsAsync()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("https://jsonplaceholder.typicode.com/posts");

        response.EnsureSuccessStatusCode(); // throws if not 2xx
        return await response.Content.ReadAsStringAsync();
    }
    
    public async Task<string> GetNamedClientPostsAsync()
    {
        var client = _factory.CreateClient("jsonplaceholder");

        var response = await client.GetAsync("posts");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}