using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace UcookBook.Tests.Integration.Helpers;

public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private const string BaseUrl = "https://localhost:7292/";
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(ServiceCollectionSetup);
    }

    private static void ServiceCollectionSetup(IServiceCollection services)
    {
        services.AddSingleton(TestWebApplicationFactoryMockHelper.GetRecipeStoreRepositoryMockWithSetup().Object);
    }

    public HttpClient CreateConfiguredHttpClient()
    {
        var httpClient = CreateClient();
        httpClient.BaseAddress = new Uri(BaseUrl);
        return httpClient;
    }
}