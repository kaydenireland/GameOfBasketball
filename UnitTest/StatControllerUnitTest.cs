using GameAPI.Controllers;
using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace GameAPI.Tests
{
    public class StatControllerTests
    {
        private readonly Mock<GameOfBasketballContext> _mockContext;
        private readonly Mock<DbSet<Stat>> _mockDbSet;

        public StatControllerTests()
        {
            _mockDbSet = new Mock<DbSet<Stat>>();

            _mockContext = new Mock<GameOfBasketballContext>();
            _mockContext.Setup(m => m.Stats).Returns(_mockDbSet.Object);
        }

        

        [Fact]
        public async Task GetStat_ReturnsNotFound_WhenStatNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Stat)null);

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.GetStat(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetStat_ReturnsStat_WhenStatExists()
        {
            // Arrange
            var stat = new Stat { Id = 1, PlayerTeamId = 1, GameId = 1, StatTypeId = 1, StatValue = 1 };
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(stat);

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.GetStat(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<Stat>>(result);
            var statResult = Assert.IsType<Stat>(okResult.Value);
            Assert.Equal(1, statResult.Id);
        }

        [Fact]
        public async Task PostStat_CreatesStat()
        {
            // Arrange
            var stat = new Stat { Id = 1, PlayerTeamId = 1, GameId = 1, StatTypeId = 1, StatValue = 1 };

            _mockDbSet.Setup(d => d.AddAsync(It.IsAny<Stat>(), It.IsAny<CancellationToken>()))
                      .Returns((Stat t, CancellationToken _) => new ValueTask<EntityEntry<Stat>>(EntityEntryMock(t)));

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.PostStat(stat);

            // Assert
            var createdAtActionResult = Assert.IsType<ActionResult<Stat>>(result).Result as CreatedAtActionResult;
            Assert.NotNull(createdAtActionResult);

            var createdStat = Assert.IsType<Stat>(createdAtActionResult.Value);
            Assert.Equal(1, createdStat.Id);
        }

        [Fact]
        public async Task PutStat_ReturnsBadRequest_WhenIdsDoNotMatch()
        {
            // Arrange
            var stat = new Stat { Id = 1, PlayerTeamId = 1, GameId = 1, StatTypeId = 1, StatValue = 1 };

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.PutStat(2, stat);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestResult>(result);
        }


        [Fact]
        public async Task DeleteStat_ReturnsNotFound_WhenStatNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Stat)null);

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.DeleteStat(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteStat_DeletesStat()
        {
            // Arrange
            var stat = new Stat { Id = 1, PlayerTeamId = 1, GameId = 1, StatTypeId = 1, StatValue = 1 };

            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(stat);

            var controller = new StatsController(_mockContext.Object);

            // Act
            var result = await controller.DeleteStat(1);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        private EntityEntry<Stat> EntityEntryMock(Stat stat)
        {
            var mockEntry = new Mock<EntityEntry<Stat>>();
            mockEntry.Setup(e => e.Entity).Returns(stat);
            mockEntry.Setup(e => e.State).Returns(EntityState.Unchanged);
            return mockEntry.Object;
        }
    }
}