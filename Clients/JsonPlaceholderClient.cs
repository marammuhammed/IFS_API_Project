using System.Net;
using System.Text;
using System.Text.Json;
using ApiFramework.Models;

namespace ApiFramework.Clients;

/// <summary>
/// Calls JSONPlaceholder. HttpClient uses HTTP/1.0 (workspace rule).
/// </summary>
public sealed class JsonPlaceholderClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonRead = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions JsonWrite = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _http;

    public JsonPlaceholderClient(string baseUrl)
    {
        var root = baseUrl.TrimEnd('/');
        _http = new HttpClient
        {
            BaseAddress = new Uri(root + "/"),
            DefaultRequestVersion = HttpVersion.Version10,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower,
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public Task<HttpResponseMessage> GetPostsAsync() =>
        _http.GetAsync("posts");

    public Task<HttpResponseMessage> GetPostAsync(int id) =>
        _http.GetAsync($"posts/{id}");

    public Task<HttpResponseMessage> CreatePostAsync(Post post)
    {
        var json = JsonSerializer.Serialize(new { post.UserId, post.Title, post.Body }, JsonWrite);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return _http.PostAsync("posts", content);
    }

    public Task<HttpResponseMessage> UpdatePostAsync(int id, Post post)
    {
        var json = JsonSerializer.Serialize(new { post.UserId, post.Title, post.Body }, JsonWrite);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return _http.PutAsync($"posts/{id}", content);
    }

    public Task<HttpResponseMessage> DeletePostAsync(int id) =>
        _http.DeleteAsync($"posts/{id}");

    public static List<Post>? ParsePosts(string json) =>
        JsonSerializer.Deserialize<List<Post>>(json, JsonRead);

    public static Post? ParsePost(string json) =>
        JsonSerializer.Deserialize<Post>(json, JsonRead);

    public void Dispose() => _http.Dispose();
}
