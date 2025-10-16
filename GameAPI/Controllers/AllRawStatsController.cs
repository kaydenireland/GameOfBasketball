using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllRawStatsController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public AllRawStatsController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/AllRawStats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AllRawStat>>> GetAllRawStats()
        {
            return await _context.AllRawStats.ToListAsync();
        }

        // GET: api/AllRawStats/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AllRawStat>> GetAllRawStat(int id)
        {
            var allRawStat = await _context.AllRawStats.FindAsync(id);

            if (allRawStat == null)
            {
                return NotFound();
            }

            return allRawStat;
        }
    }
}