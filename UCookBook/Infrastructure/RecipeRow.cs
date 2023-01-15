using UCookBook.Model;

namespace UCookBook.Infrastructure;

public class RecipeRow
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public List<IngredientsRow>? Ingredients { get; set; }
    public List<SpicesRow>? Spices { get; set; }
}