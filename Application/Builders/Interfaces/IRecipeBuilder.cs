using Application.Models;
using Application.Models.Interfaces;

namespace Application.Builders.Interfaces;

public interface IRecipeBuilder
{
    public void SetName(string? name);
    public void AddIngredient(string? name, int weight);
    public void AddSpice(string? name, int amount);
    public string GetName();
    public IReadOnlyCollection<IRecipeContent> GetIngredients();
    public IReadOnlyCollection<IRecipeContent> GetSpices();
}