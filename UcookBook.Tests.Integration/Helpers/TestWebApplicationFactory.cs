using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace UcookBook.Tests.Integration.Helpers;

public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private readonly TestWebApplicationFactoryMockHelper _testWebApplicationFactoryMockHelper = new();
    private const string BaseUrl = "https://localhost:7292/";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(ServiceCollectionSetup);
    }

    private void ServiceCollectionSetup(IServiceCollection services)
    {
        services.AddSingleton(_testWebApplicationFactoryMockHelper.RecipeStoreRepositoryMock.Object);
    }

    public HttpClient CreateConfiguredHttpClient()
    {
        var httpClient = CreateClient();
        httpClient.BaseAddress = new Uri(BaseUrl);
        return httpClient;
    }

    public TestWebApplicationFactoryMockHelper GetTestWebApplicationFactoryMockHelper() =>
        _testWebApplicationFactoryMockHelper;
}