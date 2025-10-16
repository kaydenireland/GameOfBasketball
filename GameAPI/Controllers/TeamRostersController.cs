using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamRostersController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public TeamRostersController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/TeamRosters
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamRoster>>> GetTeamRosters()
        {
            if (_context.TeamRosters == null)
            {
                return NotFound();
            }
            return await _context.TeamRosters.ToListAsync();
        }

        // GET: api/TeamRosters/5
        [HttpGet("{teamID}")]
        public async Task<ActionResult<IEnumerable<TeamRoster>>> GetTeamRoster(int teamID)
        {
            if (_context.TeamRosters == null)
            {
                return NotFound();
            }
            var allRoster = await _context.TeamRosters.ToListAsync();

            if (allRoster == null)
            {
                return NotFound();
            }

            // LINQ
            var teamRoster = allRoster.Where(x => x.TeamId == teamID).ToList();

            return teamRoster;
        }
    }
}