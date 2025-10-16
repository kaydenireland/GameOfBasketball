using GameAPI.Controllers;
using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace UnitTest
{
    public class GameControllerUnitTest
    {
        private readonly Mock<GameOfBasketballContext> _mockContext;
        private readonly Mock<DbSet<Game>> _mockDbSet;

        public GameControllerUnitTest()
        {
            _mockDbSet = new Mock<DbSet<Game>>();

            _mockContext = new Mock<GameOfBasketballContext>();
            _mockContext.Setup(m => m.Games).Returns(_mockDbSet.Object);
        }

        


        [Fact]
        public async Task GetGame_ReturnsNotFound_WhenGameNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Game)null);

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.GetGame(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
        }



        [Fact]
        public async Task GetGame_ReturnsGame_WhenTeamExists()
        {
            // Arrange
            var game = new Game { Id = 1, HomeTeamId = 1, AwayTeamId = 2, Location = null, GameDateTime = new DateTimeOffset() };
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(game);

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.GetGame(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<Game>>(result);
            var gameResult = Assert.IsType<Game>(okResult.Value);
            Assert.Equal(1, gameResult.Id);
        }

        [Fact]
        public async Task PostGame_CreatesGame()
        {
            // Arrange
            var game = new Game { Id = 1, HomeTeamId = 1, AwayTeamId = 2, Location = null, GameDateTime = new DateTimeOffset() };

            _mockDbSet.Setup(d => d.AddAsync(It.IsAny<Game>(), It.IsAny<CancellationToken>()))
                      .Returns((Game t, CancellationToken _) => new ValueTask<EntityEntry<Game>>(EntityEntryMock(t)));

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.PostGame(game);

            // Assert
            var createdAtActionResult = Assert.IsType<ActionResult<Game>>(result).Result as CreatedAtActionResult;
            Assert.NotNull(createdAtActionResult);

            var createdGame = Assert.IsType<Game>(createdAtActionResult.Value);
            Assert.Equal(1, createdGame.Id);
        }



        [Fact]
        public async Task PutGame_ReturnsBadRequest_WhenIdsDoNotMatch()
        {
            // Arrange
            var game = new Game { Id = 1, HomeTeamId = 1, AwayTeamId = 2, Location = null, GameDateTime = new DateTimeOffset() };

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.PutGame(2, game);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestResult>(result);
        }




        




        [Fact]
        public async Task DeleteGame_ReturnsNotFound_WhenGameNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Game) null);

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.DeleteGame(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteGame_DeletesGames()
        {
            // Arrange
            var game = new Game { Id = 1, HomeTeamId = 1, AwayTeamId = 2, Location = null, GameDateTime = new DateTimeOffset() };

            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(game);

            var controller = new GamesController(_mockContext.Object);

            // Act
            var result = await controller.DeleteGame(1);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        private EntityEntry<Game> EntityEntryMock(Game game)
        {
            var mockEntry = new Mock<EntityEntry<Game>>();
            mockEntry.Setup(e => e.Entity).Returns(game);
            mockEntry.Setup(e => e.State).Returns(EntityState.Unchanged);
            return mockEntry.Object;
        }




    }
}


