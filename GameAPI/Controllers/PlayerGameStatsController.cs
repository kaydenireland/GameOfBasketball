using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerGameStatsController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public PlayerGameStatsController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/PlayerGameStats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerGameStat>>> GetPlayerGameStats()
        {
            return await _context.PlayerGameStats.ToListAsync();
        }

        // GET: api/PlayerGameStats/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PlayerGameStat>> GetPlayerGameStat(int id)
        {
            var playerGameStat = await _context.PlayerGameStats.FindAsync(id);

            if (playerGameStat == null)
            {
                return NotFound();
            }

            return playerGameStat;
        }
    }
}