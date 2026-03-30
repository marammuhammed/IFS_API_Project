using System.Net;
using ApiFramework.Clients;
using ApiFramework.Tests.Base;
using NUnit.Framework;

namespace ApiFramework.Tests.Posts;

public class GetPostByIdTests : ApiTestBase
{
    [Test]
    public async Task GetPost_ExistingId_Is200()
    {
        var response = await Client.GetPostAsync(1);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var text = await response.Content.ReadAsStringAsync();
        var post = JsonPlaceholderClient.ParsePost(text);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(1));
        Assert.That(post.UserId, Is.GreaterThan(0));
        Assert.That(post.Title, Is.Not.Empty);
        Assert.That(post.Body, Is.Not.Empty);
    }

    [Test]
    public async Task GetPost_MissingId_Is404()
    {
        var response = await Client.GetPostAsync(999_999);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
