namespace httpClient.Services;

public class PostsClient
{
    rivate readonly HttpClient _httpClient;

    public PostsClient(
        HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Post>?> GetPostsAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Post>>("posts");
    }

    public async Task<Post?> GetPostByIdAsync(
        int id)
    {
        return await _httpClient.GetFromJsonAsync<Post>($"posts/{id}");
    }
}

public record Post(
    int Id, 
    int UserId, 
    string Title, 
    string Body);

