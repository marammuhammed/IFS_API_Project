using ApiFramework.Clients;
using ApiFramework.Configuration;
using NUnit.Framework;

namespace ApiFramework.Tests.Base;

public abstract class ApiTestBase
{
    protected JsonPlaceholderClient Client = null!;

    [SetUp]
    public void Setup()
    {
        Client = new JsonPlaceholderClient(AppConfig.GetBaseUrl());
    }

    [TearDown]
    public void TearDown() => Client.Dispose();
}
