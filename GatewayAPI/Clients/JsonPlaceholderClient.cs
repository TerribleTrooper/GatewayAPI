using System.Net.Http.Json;
using GatewayAPI.Models;

namespace GatewayAPI.Clients;

public class JsonPlaceholderClient
{
    private readonly HttpClient _httpClient;

    private readonly ILogger<JsonPlaceholderClient> _logger;

    public JsonPlaceholderClient(
        HttpClient httpClient,
        ILogger<JsonPlaceholderClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }


    public async Task<List<PostDTO>?> GetPostsAsync()
    {
        try
        {
            return await _httpClient
                .GetFromJsonAsync<List<PostDTO>>("posts");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while fetching posts");
            return null;
        }
    }


    public async Task<PostDTO?> GetPostByIdAsync(int id)
    {
        try
        {
            return await _httpClient
                .GetFromJsonAsync<PostDTO>($"posts/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while fetching post {PostId}", id);
            return null;
        }
    }

}