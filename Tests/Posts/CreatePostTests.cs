using System.Net;
using ApiFramework.Clients;
using ApiFramework.Models;
using ApiFramework.Tests.Base;
using NUnit.Framework;

namespace ApiFramework.Tests.Posts;

public class CreatePostTests : ApiTestBase
{
    [Test]
    public async Task CreatePost_Is201AndEchoesInput()
    {
        var input = new Post
        {
            UserId = 1,
            Title = "Test title",
            Body = "Test body"
        };



        var response = await Client.CreatePostAsync(input);
        var text = await response.Content.ReadAsStringAsync();
//print
        TestContext.WriteLine(text);
//validation
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var output = JsonPlaceholderClient.ParsePost(text);
        Assert.That(output, Is.Not.Null);
        Assert.That(output!.UserId, Is.EqualTo(input.UserId));
        Assert.That(output.Title, Is.EqualTo(input.Title));
        Assert.That(output.Body, Is.EqualTo(input.Body));
        Assert.That(output.Id, Is.GreaterThan(0));
    }
}
