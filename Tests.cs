using Xunit;
using FindDogApi.Controllers;
using FindDogApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class DogControllerTests
{
    [Fact]
    public async Task GetDogs_ReturnsOk()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<FindDogDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        using var context = new FindDogDbContext(options);
        var controller = new DogController(context);

        // Act
        var result = await controller.GetDogs(null);

        // Assert
        Assert.NotNull(result);
    }
}