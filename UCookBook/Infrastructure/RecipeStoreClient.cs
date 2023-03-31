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

    private const string BaseUrl = "https://localhost:7292/";

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public RecipeStoreClient()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    public RecipeStoreClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RecipeStoreResponse> SaveRecipeInRecipeStore(Recipe recipe)
    {
        var stringContent = new StringContent(JsonSerializer.Serialize(recipe, JsonSerializerOptions), Encoding.UTF8,
            "application/json");

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, SaveRecipeEndpoint)
        {
            Content = stringContent
        };

        var response = await _httpClient.SendAsync(httpRequest);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new RecipeStoreClientException("Failed to save the recipe");
        }

        return new RecipeStoreResponse { RecipeId = int.Parse(responseContent) };
    }

    public async Task<RecipeStoreResponse> GetRecipeFromRecipeStoreById(int id)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByIdEndpoint, id)}");

        var response = await _httpClient.SendAsync(httpRequest);
        var content = await response.Content.ReadAsStreamAsync();

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new RecipeStoreResponse(
                await JsonSerializer.DeserializeAsync<RecipeStoreError>(content, JsonSerializerOptions) ??
                throw new JsonException());
        }

        if (response.StatusCode == HttpStatusCode.InternalServerError)
        {
            throw new RecipeStoreClientException("Failed to get recipe by id");
        }

        return new RecipeStoreResponse(
            (await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions))!);
    }

    public async Task<RecipeStoreResponse?> GetRecipeFromRecipeStoreByName(string name)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"{string.Format(GetRecipeByNameEndpoint, name)}");

        var response = await _httpClient.SendAsync(httpRequest);
        var content = await response.Content.ReadAsStreamAsync();

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new RecipeStoreResponse(
                await JsonSerializer.DeserializeAsync<RecipeStoreError>(content, JsonSerializerOptions) ??
                throw new JsonException());
        }

        if (response.StatusCode == HttpStatusCode.InternalServerError)
        {
            throw new RecipeStoreClientException("Failed to get recipe by name");
        }

        return new RecipeStoreResponse(
            (await JsonSerializer.DeserializeAsync<Recipe>(content, JsonSerializerOptions))!);
    }
}