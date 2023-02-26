using System.Net;
using System.Text;
using System.Text.Json;
using Api;
using Application.Models;
using FluentAssertions;
using UcookBook.Tests.Integration.Helpers;
using Xunit;

namespace UcookBook.Tests.Integration;

public class RecipeAdditionTest
{
    private readonly HttpClient _httpClient;

    private const string SaveRecipeEndpoint = "v1/recipe";
    private const string GetRecipeByIdEndpoint = "v1/recipes/{0}";
    private const string GetRecipeByNameEndpoint = "v1/recipes/{0}";

    private static readonly JsonSerializerOptions JsonSerializerOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };
    
    public RecipeAdditionTest()
    {
        var testWebApplicationFactory = new TestWebApplicationFactory<Program>();
        _httpClient = testWebApplicationFactory.CreateConfiguredHttpClient();
    }

    [Fact]
    public async Task Save_Recipe_In_RecipeStore()
    {
        var stringContent = new StringContent(
            JsonSerializer.Serialize(TestWebApplicationFactoryMockHelper.GetTestRecipe()), Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, SaveRecipeEndpoint)
        {
            Content = stringContent
        };

        var response = await _httpClient.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Get_Recipe_By_RecipeId()
    {
        var expectedRecipe = TestWebApplicationFactoryMockHelper.GetTestRecipe();

        var request =
            new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByIdEndpoint, expectedRecipe.Id)}");

        var response = await _httpClient.SendAsync(request);
        var content = await response.Content.ReadAsStreamAsync();
        var responseObject = await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        responseObject?.Id.Should().Be(expectedRecipe.Id);
        responseObject?.Name.Should().Be(expectedRecipe.Name);
    }

    [Fact]
    public async Task Get_Recipe_By_RecipeName()
    {
        var expectedRecipe = TestWebApplicationFactoryMockHelper.GetTestRecipe();

        var request =
            new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByNameEndpoint, expectedRecipe.Name)}");

        var response = await _httpClient.SendAsync(request);
        var content = await response.Content.ReadAsStreamAsync();
        var responseObject = await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        responseObject?.Id.Should().Be(expectedRecipe.Id);
        responseObject?.Name.Should().Be(expectedRecipe.Name);
    }
}