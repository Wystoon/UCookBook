using Application.Builders;
using Application.Repositories;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class SaveRecipeAndExitOption : IMenuOption
{
    private readonly RecipeBuilder _recipeBuilder;
    private readonly DisplayRecipeSummaryOption _displayRecipeSummaryOption;
    private readonly RecipeBuildingMenu _recipeBuildingMenu;
    private readonly IRecipeStoreRepository _recipeStoreRepository;

    public SaveRecipeAndExitOption(RecipeBuilder recipeBuilder, RecipeBuildingMenu recipeBuildingMenu)
    {
        _recipeBuilder = recipeBuilder;
        _displayRecipeSummaryOption = new DisplayRecipeSummaryOption(_recipeBuilder);
        _recipeBuildingMenu = recipeBuildingMenu;
        _recipeStoreRepository = new RecipeStoreRepository();
    }

    public IStrategy ExecuteOption()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n\n--- Recipe summary: ---");
            _displayRecipeSummaryOption.ExecuteOption();
            Console.WriteLine("\n\n--- Are you sure the recipe is complete? (y/n) ---");
            var recipeCompletenessAnswer = Console.ReadLine()?.ToLower();
            switch (recipeCompletenessAnswer)
            {
                case "y":
                    var recipe = _recipeBuilder.Build();
                    _recipeStoreRepository.SaveRecipeInRecipeStore(recipe);
                    Console.WriteLine("\n--- Recipe added! ---");
                    _recipeBuildingMenu.Exit();
                    break;
                case "n":
                    Console.WriteLine("\nContinue then, please!");
                    continue;
                default:
                    Console.WriteLine("\nPlease, answer \"y\" or \"n\".");
                    continue;
            }

            break;
        }

        return null!;
    }
}