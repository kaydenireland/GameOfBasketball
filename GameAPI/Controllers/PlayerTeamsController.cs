using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerTeamsController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public PlayerTeamsController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/PlayerTeams
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerTeam>>> GetPlayerTeams()
        {
            return await _context.PlayerTeams.ToListAsync();
        }

        // GET: api/PlayerTeams/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PlayerTeam>> GetPlayerTeam(int id)
        {
            var playerTeam = await _context.PlayerTeams.FindAsync(id);

            if (playerTeam == null)
            {
                return NotFound();
            }

            return playerTeam;
        }

        // POST: api/PlayerTeams
        [HttpPost]
        public async Task<ActionResult<PlayerTeam>> PostPlayerTeam(PlayerTeam playerTeam)
        {
            _context.PlayerTeams.Add(playerTeam);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlayerTeam), new { id = playerTeam.Id }, playerTeam);
        }

        // PUT: api/PlayerTeams/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlayerTeam(int id, PlayerTeam playerTeam)
        {
            if (id != playerTeam.Id)
            {
                return BadRequest();
            }

            _context.Entry(playerTeam).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/PlayerTeams/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayerTeam(int id)
        {
            var playerTeam = await _context.PlayerTeams.FindAsync(id);
            if (playerTeam == null)
            {
                return NotFound();
            }

            _context.PlayerTeams.Remove(playerTeam);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}