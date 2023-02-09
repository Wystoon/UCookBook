using Application.Models.Interfaces;

namespace Application.Models;

public class Spice : IRecipeContent
{
    public string? Name { get; set; }
    public long Weight { get; set; }
}