using GameAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatTypesController : ControllerBase
    {
        private readonly GameOfBasketballContext _context;

        public StatTypesController(GameOfBasketballContext context)
        {
            _context = context;
        }

        // GET: api/StatTypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatType>>> GetStatTypes()
        {
            return await _context.StatTypes.ToListAsync();
        }

        // GET: api/StatTypes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatType>> GetStatType(int id)
        {
            var statType = await _context.StatTypes.FindAsync(id);

            if (statType == null)
            {
                return NotFound();
            }

            return statType;
        }

        // POST: api/StatTypes
        [HttpPost]
        public async Task<ActionResult<StatType>> PostStatType(StatType statType)
        {
            _context.StatTypes.Add(statType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStatType), new { id = statType.Id }, statType);
        }

        // PUT: api/StatTypes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStatType(int id, StatType statType)
        {
            if (id != statType.Id)
            {
                return BadRequest();
            }

            _context.Entry(statType).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/StatTypes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStatType(int id)
        {
            var statType = await _context.StatTypes.FindAsync(id);
            if (statType == null)
            {
                return NotFound();
            }

            _context.StatTypes.Remove(statType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}