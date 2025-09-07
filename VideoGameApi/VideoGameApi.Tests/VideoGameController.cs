using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameApi.Controllers;
using VideoGameApi.Data;
using Xunit;
using FluentAssertions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Moq.EntityFrameworkCore;

namespace VideoGameApi.Tests
{
    public class VideoGameControllerTests
    {
        private VideoGameDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<VideoGameDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new VideoGameDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllSeededGames()
        {
            var context = GetDbContext();
            var controller = new VideoGameController(context);

            var result = await controller.GetAllAsync();

            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            var games = okResult?.Value as List<VideoGame>;
            games.Should().NotBeNull();
            games.Should().HaveCount(4); // we seeded 4 games
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNotFound_WhenIdDoesNotExist()
        {
            var context = GetDbContext();
            var controller = new VideoGameController(context);

            var result = await controller.GetByIdAsync(999);

            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnGame_WhenIdExists()
        {
            var context = GetDbContext();
            var controller = new VideoGameController(context);

            var result = await controller.GetByIdAsync(1);

            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            var game = okResult?.Value as VideoGame;
            game.Should().NotBeNull();
            game!.Title.Should().Be("Spider Man");
        }

        [Fact]
        public async Task AddVideoGameAsync_ShouldAddNewGame_WhenValid()
        {
            var context = GetDbContext();
            var controller = new VideoGameController(context);

            var newGame = new VideoGame
            {
                Title = "Elden Ring",
                Platform = "PC",
                Developer = "FromSoftware",
                Publisher = "Bandai Namco"
            };

            var result = await controller.AddVideoGameAsync(newGame);

            result.Result.Should().BeOfType<OkObjectResult>();
            var dbGame = await context.VideoGames.FirstOrDefaultAsync(g => g.Title == "Elden Ring");
            dbGame.Should().NotBeNull();
        }

        [Fact]
        public async Task AddVideoGameAsync_ShouldReturnBadRequest_WhenGameIsNull()
        {
            var context = GetDbContext();
            var controller = new VideoGameController(context);

            var result = await controller.AddVideoGameAsync(null!);

            result.Result.Should().BeOfType<BadRequestResult>();
        }  

        [Fact]
        public async Task AddVideoGameAsync_ShouldAddNewGame_WhenValid_UsingMoqEfCore()
        {
            // Arrange
            //var mockContext = new Mock<VideoGameDbContext>();
            var mockContext = new Mock<VideoGameDbContext>(MockBehavior.Loose, new DbContextOptions<VideoGameDbContext>());

            // Setup VideoGames with an in-memory collection
            mockContext.Setup(x => x.VideoGames)
                       .ReturnsDbSet(new List<VideoGame>());

            var controller = new VideoGameController(mockContext.Object);

            var newGame = new VideoGame
            {
                Title = "Elden Ring",
                Platform = "PC",
                Developer = "FromSoftware",
                Publisher = "Bandai Namco"
            };

            // Act
            var result = await controller.AddVideoGameAsync(newGame);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            // Verify SaveChangesAsync was called
            mockContext.Verify(m => m.SaveChangesAsync(default), Times.Once);
        }

    }
}
