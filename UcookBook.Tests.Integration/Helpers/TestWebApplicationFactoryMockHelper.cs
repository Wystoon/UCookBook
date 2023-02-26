using System.Net;
using Application.Models;
using Application.Repositories;
using Moq;

namespace UcookBook.Tests.Integration.Helpers;

public class TestWebApplicationFactoryMockHelper
{
    public static Mock<IRecipeStoreRepository> GetRecipeStoreRepositoryMockWithSetup()
    {
        var recipeStoreMock = new Mock<IRecipeStoreRepository>();

        var expectedRecipe = GetTestRecipe();

        recipeStoreMock.Setup(g => g.SaveRecipe(
                GetTestRecipe()))
            .Returns(Task.FromResult(HttpStatusCode.OK));

        recipeStoreMock.Setup(g => g.GetRecipeById(
                expectedRecipe.Id))
            .Returns(Task.FromResult(expectedRecipe));

        recipeStoreMock.Setup(g => g.GetRecipeByName(
                expectedRecipe.Name!))
            .Returns(Task.FromResult(expectedRecipe)!);

        return recipeStoreMock;
    }

    public static Recipe GetTestRecipe() =>
        new()
        {
            Id = 100,
            Name = "TestRecipe",
            Ingredients = new List<Ingredient>
            {
                new()
                {
                    Name = "TestIngredient1",
                    Weight = 123
                },
                new()
                {
                    Name = "TestIngredient2",
                    Weight = 323
                }
            },
            Spices = new List<Spice>
            {
                new()
                {
                    Name = "TestSpice1",
                    Weight = 423
                },
                new()
                {
                    Name = "TestSpice2",
                    Weight = 523
                },
                new()
                {
                    Name = "TestSpice3",
                    Weight = 623
                }
            }
        };
}