using Application.Builders.Interfaces;
using Application.Models;

namespace Application.Builders;

public class RecipeBuilder : IRecipeBuilder
{
    private Recipe? _recipe;
    private string? _name;
    private List<Ingredient> _ingredients = new();
    private List<Spice> _spices = new();

    public Recipe Build()
    {
        var recipe = new Recipe
        {
            Name = _name,
            Ingredients = _ingredients,
            Spices = _spices
        };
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
        _ingredients.Add(new Ingredient(name, weight));
    }

    public void AddSpice(string? name, int amount)
    {
        _spices.Add(new Spice(name, amount));
    }

    public string GetName()
    {
        return _name ?? "no-name-yet";
    }

    public IReadOnlyCollection<Ingredient> GetIngredients()
    {
        return _ingredients;
    }

    public IReadOnlyCollection<Spice> GetSpices()
    {
        return _spices;
    }
}