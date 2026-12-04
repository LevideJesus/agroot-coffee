using Agroot.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Agroot.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Agroot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReadingsController : ControllerBase
    {
        private readonly AgrootDbContext _context;

        public ReadingsController(AgrootDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<Reading>>> GetReadings()
        {
            var reading = await _context.Readings.ToListAsync();
            return Ok(reading);
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<Reading>> GetReadingById(int id)
        {
            var reading = await _context.Readings.FindAsync(id);

            if (reading is null)
            {
                return NotFound();
            }

            return Ok(reading);
        }

        [HttpPost]

        public async Task<ActionResult<Reading>> CreateReading([FromBody] Reading reading)
        {
            _context.Readings.Add(reading);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReadingById), new { id = reading.Id }, reading);
        }
    }
}