using System.Net;
using System.Text;
using System.Text.Json;
using Api;
using Application.Models;
using Application.Repositories;
using FluentAssertions;
using Moq;
using UcookBook.Tests.Integration.Helpers;
using Xunit;

namespace UcookBook.Tests.Integration;

public class RecipeAdditionTest
{
    private readonly HttpClient _httpClient;
    private readonly Mock<IRecipeStoreRepository> _recipeStoreRepositoryMock;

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
        _recipeStoreRepositoryMock = testWebApplicationFactory
            .GetTestWebApplicationFactoryMockHelper().RecipeStoreRepositoryMock;
        _httpClient = testWebApplicationFactory.CreateConfiguredHttpClient();
    }

    [Fact]
    public async Task Save_Recipe_In_RecipeStore()
    {
        var stringContent = new StringContent(
            JsonSerializer.Serialize(CreateTestRecipe()), Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, SaveRecipeEndpoint)
        {
            Content = stringContent
        };

        var response = await _httpClient.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Get_Recipe_By_RecipeId()
    {
        var expectedRecipe = CreateTestRecipe();

        _recipeStoreRepositoryMock.Setup(g => g.GetRecipeById(
                expectedRecipe.Id))
            .Returns(Task.FromResult(expectedRecipe)!);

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
        var expectedRecipe = CreateTestRecipe();

        _recipeStoreRepositoryMock.Setup(g => g.GetRecipeByName(
                expectedRecipe.Name!))
            .Returns(Task.FromResult(expectedRecipe)!);

        var request =
            new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByNameEndpoint, expectedRecipe.Name)}");

        var response = await _httpClient.SendAsync(request);
        var content = await response.Content.ReadAsStreamAsync();
        var responseObject = await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        responseObject?.Id.Should().Be(expectedRecipe.Id);
        responseObject?.Name.Should().Be(expectedRecipe.Name);
    }

    [Fact]
    public async Task Search_Public_Recipes()
    {
        var expectedRecipe = CreateTestRecipe();

        _recipeStoreRepositoryMock.Setup(g => g.SearchPublicRecipes(
                "cake",
                "tester@example.com"))
            .Returns(Task.FromResult<IEnumerable<Recipe>>(new[] { expectedRecipe })!);

        var request =
            new HttpRequestMessage(HttpMethod.Get, "v1/recipes/search?query=cake&requestedBy=tester@example.com");

        var response = await _httpClient.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static Recipe CreateTestRecipe() =>
        new()
        {
            Name = "TestRecipe",
            Ingredients = new List<Ingredient>
            {
                new()
                {
                    Name = "TestIngredient1",
                    Weight = 123
                },
                new()
                {
                    Name = "TestIngredient2",
                    Weight = 323
                }
            },
            Spices = new List<Spice>
            {
                new()
                {
                    Name = "TestSpice1",
                    Weight = 423
                },
                new()
                {
                    Name = "TestSpice2",
                    Weight = 523
                },
                new()
                {
                    Name = "TestSpice3",
                    Weight = 623
                }
            }
        };
}
