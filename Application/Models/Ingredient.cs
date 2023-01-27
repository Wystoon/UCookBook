using Application.Models.Interfaces;

namespace Application.Models;

public class Ingredient : IRecipeContent
{
    public string? Name { get; set; }
    public long Weight { get; set; }
}