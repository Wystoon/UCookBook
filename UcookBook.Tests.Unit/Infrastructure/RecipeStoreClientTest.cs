using System.Net;
using System.Text.Json;
using Application.Models;
using Moq;
using Moq.Protected;
using UCookBook.Infrastructure;
using Xunit;

namespace UcookBook.Tests.Unit.Infrastructure;

public class RecipeStoreClientTest
{
    private const string BaseUrl = "https://localhost:7292/";
    
    private readonly Mock<DelegatingHandler> _httpClientHandlerMock;
    private readonly RecipeStoreClient _recipeStoreClient;

    public RecipeStoreClientTest()
    {
        _httpClientHandlerMock = new Mock<DelegatingHandler>();
        _httpClientHandlerMock.As<IDisposable>().Setup(s => s.Dispose());
        var httpClient = new HttpClient(_httpClientHandlerMock.Object)
        {
            BaseAddress = new Uri("https://localhost:7292/")
        };
        _recipeStoreClient = new RecipeStoreClient(httpClient);
    }

    [Fact]
    public async Task Save_Recipe_In_Recipe_Store()
    {
        var recipe = CreateTestRecipe(100, "TestRecipe");

        _httpClientHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(p => 
                        p.RequestUri == new Uri($"{BaseUrl}v1/recipe")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK))
            .Verifiable();

        await _recipeStoreClient.SaveRecipeInRecipeStore(recipe);

        _httpClientHandlerMock.Verify();
    }

    [Fact]
    public async Task Get_Recipe_By_RecipeId()
    {
        const int recipeId = 100;
        var recipe = CreateTestRecipe(recipeId, "TestRecipe");

        _httpClientHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(
                    p => p.RequestUri == new Uri($"{BaseUrl}v1/recipes/{recipeId}")
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(recipe))
            })
            .Verifiable();

        await _recipeStoreClient.GetRecipeFromRecipeStoreById(recipeId);

        _httpClientHandlerMock.Verify();
    }

    [Fact]
    public async Task Get_Recipe_By_RecipeName()
    {
        const string recipeName = "TestRecipe";
        var recipe = CreateTestRecipe(100, recipeName);

        _httpClientHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(
                    p => p.RequestUri == new Uri($"{BaseUrl}v1/recipes/{recipeName}")
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(recipe))
            })
            .Verifiable();

        await _recipeStoreClient.GetRecipeFromRecipeStoreByName(recipeName);

        _httpClientHandlerMock.Verify();
    }

    private static Recipe CreateTestRecipe(int recipeId, string recipeName)
    {
        return new Recipe
        {
            Id = recipeId,
            Name = recipeName,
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
}