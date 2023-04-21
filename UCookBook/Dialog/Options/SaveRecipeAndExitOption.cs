using Application.Builders;
using UCookBook.Dialog.Interfaces;
using UCookBook.Dialog.Menus;
using UCookBook.Infrastructure;
using UCookBook.Strategies;

namespace UCookBook.Dialog.Options;

public class SaveRecipeAndExitOption : IMenuOption
{
    private readonly RecipeBuilder _recipeBuilder;
    private readonly DisplayRecipeSummaryFallbackMessageStrategy _displayRecipeSummaryFallbackMessageStrategy;
    private readonly RecipeBuildingMenu _recipeBuildingMenu;
    private readonly IRecipeStoreClient _recipeStoreClient;

    public SaveRecipeAndExitOption(RecipeBuilder recipeBuilder, RecipeBuildingMenu recipeBuildingMenu, IRecipeStoreClient recipeStoreClient)
    {
        _recipeBuilder = recipeBuilder;
        _displayRecipeSummaryFallbackMessageStrategy = new DisplayRecipeSummaryFallbackMessageStrategy(_recipeBuilder);
        _recipeBuildingMenu = recipeBuildingMenu;
        _recipeStoreClient = recipeStoreClient;
    }

    public async Task<IStrategy?> ExecuteOption()
    {
        var isWrongInputValue = false;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n\n--- Recipe summary: ---");
            _displayRecipeSummaryFallbackMessageStrategy.Execute();
            Console.WriteLine("\n\n--- Are you sure the recipe is complete? (y/n) ---");

            if (isWrongInputValue)
            {
                Console.WriteLine("\nPlease, answer \"y\" or \"n\".");
            }

            var recipeCompletenessAnswer = Console.ReadLine()?.ToLower();
            switch (recipeCompletenessAnswer)
            {
                case "y":
                    var recipe = _recipeBuilder.Build();

                    var response = await _recipeStoreClient.SaveRecipeInRecipeStore(recipe);

                    _recipeBuildingMenu.Exit();

                    return await Task.FromResult<IStrategy?>(new RecipeAddedFallbackMessageStrategy(response.Recipe.Id));
                case "n":
                    return await Task.FromResult<IStrategy?>(new ContinueRecipeAdditionFallbackMessageStrategy());
                default:
                    isWrongInputValue = true;
                    continue;
            }
        }
    }
}