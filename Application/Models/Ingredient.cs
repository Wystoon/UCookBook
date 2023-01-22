using Application.Models.Interfaces;

namespace Application.Models;

public class Ingredient : IRecipeContent
{
    private readonly string? _ingredientName;
    private readonly long _ingredientWeight;

    public Ingredient(string? ingredientName, long ingredientWeight)
    {
        _ingredientName = ingredientName;
        _ingredientWeight = ingredientWeight;
    }

    public string? GetName()
    {
        return _ingredientName;
    }

    public long GetWeight()
    {
        return _ingredientWeight;
    }

    public string GetNameAndWeightString()
    {
        return $"{GetWeight()} of {GetName()}";
    }
}