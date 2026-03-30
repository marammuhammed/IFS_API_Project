namespace ApiFramework.Models;

// JSON uses camelCase (userId, …). We deserialize with PropertyNameCaseInsensitive.
public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
}
