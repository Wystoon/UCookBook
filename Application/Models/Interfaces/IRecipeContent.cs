namespace Application.Models.Interfaces;

public interface IRecipeContent
{
    public string? Name { get; }
    public long Weight { get; }
    public string GetNameAndWeightString() => $"{Weight}g of {Name}";

}