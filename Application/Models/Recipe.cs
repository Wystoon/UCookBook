using Application.Models.Interfaces;

namespace Application.Models;

public class Recipe
{
    public Recipe()
    {
    }

    public Recipe(string? name, List<Ingredient> ingredients, List<Spice> spices, int id = default)
    {
        Id = id;
        Name = name;
        Ingredients = ingredients;
        Spices = spices;
    }

    public void DisplayRecipeContent(IReadOnlyCollection<IRecipeContent> recipeContents)
    {
        Console.WriteLine(
            $"\n\n{recipeContents.First().GetType().Name}s:\n");
        foreach (var component in recipeContents)
        {
            Console.WriteLine($"{component.GetNameAndWeightString()}");
        }
    }

    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsPublic { get; set; }
    public string? OwnerEmail { get; set; }
    public List<Ingredient> Ingredients { get; set; } = new();
    public List<Spice> Spices { get; set; } = new();
}
