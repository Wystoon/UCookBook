using Application.Models.Interfaces;

namespace Application.Models;

public class Recipe
{
    public Recipe()
    {
    }

    public Recipe(string? name, List<Spice> spices, List<Ingredient> ingredients)
    {
        Name = name;
        Spices = spices;
        Ingredients = ingredients;
    }
    
    public void DisplayRecipeContent(IReadOnlyCollection<IRecipeContent> recipeContents)
    {
        Console.WriteLine(
            $"\n\n{recipeContents.First().GetType().Name}s:\n");
        foreach (var component in recipeContents)
        {
            Console.WriteLine($"{component.GetWeight()}g of {component.GetName()}");
        }
    }

    public int Id { get; set; }
    public string? Name { get; set; }
    public List<Spice> Spices { get; set; } = new();
    public List<Ingredient> Ingredients { get; set; } = new();
}