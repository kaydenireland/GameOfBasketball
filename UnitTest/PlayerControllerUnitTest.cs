using GameAPI.Controllers;
using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace UnitTest
{
    public class PlayerControllerUnitTest
    {
        private readonly Mock<GameOfBasketballContext> _mockContext;
        private readonly Mock<DbSet<Player>> _mockDbSet;

        public PlayerControllerUnitTest()
        {
            _mockDbSet = new Mock<DbSet<Player>>();

            _mockContext = new Mock<GameOfBasketballContext>();
            _mockContext.Setup(m => m.Players).Returns(_mockDbSet.Object);
        }

       


        [Fact]
        public async Task GetPlayer_ReturnsNotFound_WhenPlayerNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Player)null);

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.GetPlayer(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
        }



        [Fact]
        public async Task GetPlayer_ReturnsPlayer_WhenTeamExists()
        {
            // Arrange
            var player = new Player { Id = 1, FirstName = "First", LastName = "Last" };
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(player);

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.GetPlayer(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<Player>>(result);
            var playerResult = Assert.IsType<Player>(okResult.Value);
            Assert.Equal(1, playerResult.Id);
        }

        [Fact]
        public async Task PostPlayer_CreatesPlayer()
        {
            // Arrange
            var player = new Player { Id = 1, FirstName = "First", LastName = "Last" };

            _mockDbSet.Setup(d => d.AddAsync(It.IsAny<Player>(), It.IsAny<CancellationToken>()))
                      .Returns((Player t, CancellationToken _) => new ValueTask<EntityEntry<Player>>(EntityEntryMock(t)));

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.PostPlayer(player);

            // Assert
            var createdAtActionResult = Assert.IsType<ActionResult<Player>>(result).Result as CreatedAtActionResult;
            Assert.NotNull(createdAtActionResult);

            var createdPlayer = Assert.IsType<Player>(createdAtActionResult.Value);
            Assert.Equal(1, createdPlayer.Id);
        }



        [Fact]
        public async Task PutPlayer_ReturnsBadRequest_WhenIdsDoNotMatch()
        {
            // Arrange
            var player = new Player { Id = 1, FirstName = "First", LastName = "Last" };

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.PutPlayer(2, player);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestResult>(result);
        }





        private EntityEntry<Player> EntityEntryMock(Player player)
        {
            var mockEntry = new Mock<EntityEntry<Player>>();
            mockEntry.Setup(e => e.Entity).Returns(player);
            mockEntry.Setup(e => e.State).Returns(EntityState.Unchanged);
            return mockEntry.Object;
        }




        [Fact]
        public async Task DeletePlayer_ReturnsNotFound_WhenPlayerNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Player)null);

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.DeletePlayer(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeletePlayer_DeletesPlayers()
        {
            // Arrange
            var player = new Player { Id = 1, FirstName = "First", LastName = "Last" };

            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(player);

            var controller = new PlayersController(_mockContext.Object);

            // Act
            var result = await controller.DeletePlayer(1);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }




    }
}

    
