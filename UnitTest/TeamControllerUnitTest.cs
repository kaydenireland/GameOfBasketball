using GameAPI.Controllers;
using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Moq;

namespace GameAPI.Tests
{
    public class TeamsControllerTests
    {
        private readonly Mock<GameOfBasketballContext> _mockContext;
        private readonly Mock<DbSet<Team>> _mockDbSet;

        public TeamsControllerTests()
        {
            _mockDbSet = new Mock<DbSet<Team>>();

            _mockContext = new Mock<GameOfBasketballContext>();
            _mockContext.Setup(m => m.Teams).Returns(_mockDbSet.Object);
        }


        [Fact]
        public async Task GetTeam_ReturnsNotFound_WhenTeamNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Team)null);

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.GetTeam(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetTeam_ReturnsTeam_WhenTeamExists()
        {
            // Arrange
            var team = new Team { Id = 1, TeamName = "Team A" };
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(team);

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.GetTeam(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<Team>>(result);
            var teamResult = Assert.IsType<Team>(okResult.Value);
            Assert.Equal(1, teamResult.Id);
        }

        [Fact]
        public async Task PostTeam_CreatesTeam()
        {
            // Arrange
            var team = new Team { Id = 1, TeamName = "Team A" };

            _mockDbSet.Setup(d => d.AddAsync(It.IsAny<Team>(), It.IsAny<CancellationToken>()))
                      .Returns((Team t, CancellationToken _) => new ValueTask<EntityEntry<Team>>(EntityEntryMock(t)));

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.PostTeam(team);

            // Assert
            var createdAtActionResult = Assert.IsType<ActionResult<Team>>(result).Result as CreatedAtActionResult;
            Assert.NotNull(createdAtActionResult);

            var createdTeam = Assert.IsType<Team>(createdAtActionResult.Value);
            Assert.Equal(1, createdTeam.Id);
        }

        [Fact]
        public async Task PutTeam_ReturnsBadRequest_WhenIdsDoNotMatch()
        {
            // Arrange
            var team = new Team { Id = 1, TeamName = "Team A" };

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.PutTeam(2, team);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestResult>(result);
        }

        

        [Fact]
        public async Task DeleteTeam_ReturnsNotFound_WhenTeamNotFound()
        {
            // Arrange
            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync((Team)null);

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.DeleteTeam(1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteTeam_DeletesTeam()
        {
            // Arrange
            var team = new Team { Id = 1, TeamName = "Team A" };

            _mockDbSet.Setup(d => d.FindAsync(It.IsAny<int>())).ReturnsAsync(team);

            var controller = new TeamsController(_mockContext.Object);

            // Act
            var result = await controller.DeleteTeam(1);

            // Assert
            var noContentResult = Assert.IsType<NoContentResult>(result);
        }

        private EntityEntry<Team> EntityEntryMock(Team team)
        {
            var mockEntry = new Mock<EntityEntry<Team>>();
            mockEntry.Setup(e => e.Entity).Returns(team);
            mockEntry.Setup(e => e.State).Returns(EntityState.Unchanged);
            return mockEntry.Object;
        }
    }
}