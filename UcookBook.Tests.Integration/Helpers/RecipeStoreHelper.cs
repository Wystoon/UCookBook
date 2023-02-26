using System.Net;
using System.Text.Json;
using Application.Models;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace UcookBook.Tests.Integration.Helpers;

public class RecipeStoreHelper
{
    private readonly WireMockServer _recipeStoreMock;

    public RecipeStoreHelper()
    {
        _recipeStoreMock = WireMockServer.Start();
    }

    public string GetUrl()
    {
        return _recipeStoreMock.Urls[0];
    }

    public void Dispose()
    {
        _recipeStoreMock.Dispose();
    }
    
    public void MockSaveRecipeEndpoint(Recipe recipe,
        HttpStatusCode httpStatusCode = HttpStatusCode.OK)
    {
        _recipeStoreMock.Given(
                Request.Create()
                    .WithPath("/v1/recipe")
                    .WithBody(JsonSerializer.Serialize(recipe))
                    .UsingPost()
            )
            .RespondWith(
                Response.Create()
                    .WithStatusCode(httpStatusCode)
            );
    }

    public void MockGetRecipeByIdEndpoint(Recipe recipe,
        HttpStatusCode httpStatusCode = HttpStatusCode.OK)
    {
        _recipeStoreMock.Given(
                Request.Create()
                    .WithPath($"/v1/recipes/{recipe.Id}")
                    .UsingGet()
            )
            .RespondWith(
                Response.Create()
                    .WithStatusCode(httpStatusCode)
                    .WithBody(JsonSerializer.Serialize(recipe))
            );
    }

    public void MockGetRecipeByNameEndpoint(Recipe recipe,
        HttpStatusCode httpStatusCode = HttpStatusCode.OK)
    {
        _recipeStoreMock.Given(
                Request.Create()
                    .WithPath($"/v1/recipes/{recipe.Name}")
                    .UsingGet()
            )
            .RespondWith(
                Response.Create()
                    .WithStatusCode(httpStatusCode)
                    .WithBody(JsonSerializer.Serialize(recipe))
            );
    }
}