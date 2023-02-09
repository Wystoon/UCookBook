using Application.Builders.Interfaces;
using Application.Models;
using Application.Models.Interfaces;

namespace Application.Builders;

public class RecipeBuilder : IRecipeBuilder
{
    private Recipe? _recipe;
    private string? _name;
    private List<Ingredient> _ingredients = new();
    private List<Spice> _spices = new();

    public Recipe Build()
    {
        var recipe = new Recipe(_name, _ingredients, _spices);
        
        _recipe = recipe;
        Reset();
        return _recipe;
    }

    private void Reset()
    {
        _name = null;
        _ingredients = new List<Ingredient>();
        _spices = new List<Spice>();
    }

    public void SetName(string? name)
    {
        _name = name;
    }

    public void AddIngredient(string? name, int weight)
    {
        _ingredients.Add(new Ingredient{ Name = name, Weight = weight});
    }

    public void AddSpice(string? name, int weight)
    {
        _spices.Add(new Spice { Name = name, Weight = weight});
    }

    public string GetName()
    {
        return _name ?? "no-name-yet";
    }

    public IReadOnlyCollection<IRecipeContent> GetIngredients() => _ingredients;

    public IReadOnlyCollection<IRecipeContent> GetSpices() => _spices;
}