using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.HttpClient;
using UCookBook.Strategies;
using UCookBook.Strategies.Interfaces;

namespace UCookBook.Dialog.Options;

public class SaveRecipeAndExitOption : IMenuOption
{
    private readonly RecipeBuilder _recipeBuilder;
    private readonly DisplayRecipeSummaryFallbackMessageStrategy _displayRecipeSummaryFallbackMessageStrategy;
    private readonly RecipeBuildingMenu _recipeBuildingMenu;
    private readonly RecipeStoreClient _recipeStoreClient;

    public SaveRecipeAndExitOption(RecipeBuilder recipeBuilder, RecipeBuildingMenu recipeBuildingMenu)
    {
        _recipeBuilder = recipeBuilder;
        _displayRecipeSummaryFallbackMessageStrategy = new DisplayRecipeSummaryFallbackMessageStrategy(_recipeBuilder);
        _recipeBuildingMenu = recipeBuildingMenu;
        _recipeStoreClient = new RecipeStoreClient();
    }

    public IStrategy ExecuteOption()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n\n--- Recipe summary: ---");
            _displayRecipeSummaryFallbackMessageStrategy.Execute();
            Console.WriteLine("\n\n--- Are you sure the recipe is complete? (y/n) ---");
            var recipeCompletenessAnswer = Console.ReadLine()?.ToLower();
            switch (recipeCompletenessAnswer)
            {
                case "y":
                    var recipe = _recipeBuilder.Build();
                    _recipeStoreClient.SaveRecipeInRecipeStore(recipe).ConfigureAwait(true);

                    Console.WriteLine("\n--- Recipe added! ---"); // not displaying

                    _recipeBuildingMenu.Exit();
                    break;
                case "n":
                    Console.WriteLine("\nContinue then, please!"); // not working correctly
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