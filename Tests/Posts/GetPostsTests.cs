using System.Net;
using ApiFramework.Clients;
using ApiFramework.Tests.Base;
using NUnit.Framework;

namespace ApiFramework.Tests.Posts;

public class GetPostsTests : ApiTestBase
{
    [Test]
    public async Task GetPosts_Is200Ok()
    {
        var response = await Client.GetPostsAsync();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task GetPosts_Has100Items()
    {
        var response = await Client.GetPostsAsync();
        var text = await response.Content.ReadAsStringAsync();
        var posts = JsonPlaceholderClient.ParsePosts(text);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts!.Count, Is.EqualTo(100));
    }

    [Test]
    public async Task GetPosts_ItemsHaveRequiredFields()
    {
        var response = await Client.GetPostsAsync();
        var text = await response.Content.ReadAsStringAsync();
        var posts = JsonPlaceholderClient.ParsePosts(text);

        Assert.That(posts, Is.Not.Null.And.Not.Empty);

        foreach (var p in posts!)
        {
            Assert.That(p.Id, Is.GreaterThan(0));
            Assert.That(p.UserId, Is.GreaterThan(0));
            Assert.That(p.Title, Is.Not.Empty);
            Assert.That(p.Body, Is.Not.Empty);
        }
    }
}
