using Application.Repositories;
using Moq;

namespace UcookBook.Tests.Integration.Helpers;

public class TestWebApplicationFactoryMockHelper
{
    public Mock<IRecipeStoreRepository> RecipeStoreRepositoryMock { get; } = new();
}