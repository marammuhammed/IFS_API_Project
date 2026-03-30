using System.Net;
using ApiFramework.Clients;
using ApiFramework.Models;
using ApiFramework.Tests.Base;
using NUnit.Framework;

namespace ApiFramework.Tests.Posts;

public class UpdatePostTests : ApiTestBase
{
    [Test]
    public async Task UpdatePost_Is200()
    {
        var input = new Post
        {
            UserId = 1,
            Title = "Updated title",
            Body = "Updated body"
        };

        var response = await Client.UpdatePostAsync(1, input);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var text = await response.Content.ReadAsStringAsync();
        var output = JsonPlaceholderClient.ParsePost(text);

        Assert.That(output, Is.Not.Null);
        Assert.That(output!.Id, Is.EqualTo(1));
        Assert.That(output.Title, Is.EqualTo(input.Title));
        Assert.That(output.Body, Is.EqualTo(input.Body));
    }
}
