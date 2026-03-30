using System.Net;
using ApiFramework.Tests.Base;
using NUnit.Framework;

namespace ApiFramework.Tests.Posts;

public class DeletePostTests : ApiTestBase
{
    [Test]
    public async Task DeletePost_Is200()
    {
        var response = await Client.DeletePostAsync(1);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
