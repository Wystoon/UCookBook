using System.Net;
using System.Text;
using System.Text.Json;
using Application.Exceptions;
using Application.Models;

namespace UCookBook.Infrastructure;

public class RecipeStoreClient
{
    private readonly HttpClient _httpClient;

    private const string SaveRecipeEndpoint = "v1/recipe";
    private const string GetRecipeByIdEndpoint = "v1/recipes/{0}";
    private const string GetRecipeByNameEndpoint = "v1/recipes/{0}";

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public RecipeStoreClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SaveRecipeInRecipeStore(Recipe recipe)
    {
        var stringContent = new StringContent(JsonSerializer.Serialize(recipe, JsonSerializerOptions), Encoding.UTF8,
            "application/json");

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, SaveRecipeEndpoint)
        {
            Content = stringContent
        };

        var response = await _httpClient.SendAsync(httpRequest);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new BadRequestException("Wrong parameter type/value entered");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new RecipeStoreClientException("Failed to get recipe by id");
        }
    }

    public async Task<Recipe> GetRecipeFromRecipeStoreById(int id)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByIdEndpoint, id)}");

        var response = await _httpClient.SendAsync(httpRequest);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new RecipeNotFoundException($"Recipe with id: {id} was not found");
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new BadRequestException("Wrong parameter type/value entered");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new RecipeStoreClientException("Failed to get recipe by id");
        }

        var content = await response.Content.ReadAsStreamAsync();
        var responseObject = await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions);

        return responseObject!;
    }

    public async Task<Recipe> GetRecipeFromRecipeStoreByName(string name)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByNameEndpoint, name)}");

        var response = await _httpClient.SendAsync(httpRequest);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new RecipeNotFoundException($"Recipe with name: {name} was not found");
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new BadRequestException("Wrong parameter type/value entered");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new RecipeStoreClientException("Failed to get recipe by name");
        }

        var content = await response.Content.ReadAsStreamAsync();
        var responseObject = await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions);

        return responseObject!;
    }
}