using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonStatsController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public SeasonStatsController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/SeasonStats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeasonStat>>> GetSeasonStats()
        {
            if (_context.SeasonStats == null)
            {
                return NotFound();
            }
            return await _context.SeasonStats.ToListAsync();
        }

        // GET: api/SeasonStats/5
        [HttpGet("player/{playerID}")]
        public async Task<ActionResult<IEnumerable<SeasonStat>>> GetAllStatsByPlayerID(int playerID)
        {
            if (_context.SeasonStats == null)
            {
                return NotFound();
            }

            // LINQ
            var allStats = await _context.SeasonStats.ToListAsync();
            var playerStats = allStats.Where(x => x.Id == playerID).ToList();
            return playerStats;
        }

    }
}