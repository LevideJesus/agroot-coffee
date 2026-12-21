using Agroot.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Agroot.Api.Data;
using Microsoft.EntityFrameworkCore;
using Agroot.Api.Services;

namespace Agroot.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReadingsController : ControllerBase
    {
        private readonly AgrootDbContext _context;
        private readonly AlertService _alertService;
        private readonly ILogger<ReadingsController> _logger;
        private readonly INotificationSender _notificationSender;

        public ReadingsController(AgrootDbContext context, AlertService alertService, ILogger<ReadingsController> logger, INotificationSender notificationSender)
        {
            _context = context;
            _alertService = alertService;
            _logger = logger;
            _notificationSender = notificationSender;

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

            var alerts = _alertService.CheckAlerts(reading);

            foreach (var alertCheck in alerts)
            {
                _logger.LogWarning("Device {DeviceId}: {Alert}", reading.DeviceId, alertCheck);

                var newAlert = new Alert { ReadingId = reading.Id, Message = alertCheck };

                _context.Alerts.Add(newAlert);
            }

            await _context.SaveChangesAsync();

           
            foreach (var alertCheck in alerts)
            {
                try
                {
                   await _notificationSender.SendNotificationAsync($"Device {reading.DeviceId}: {alertCheck}"); 
                }
                catch(HttpRequestException ex)
                {
                    _logger.LogError(ex, "Could not send alert for device {DeviceId}", reading.DeviceId);
                }
            }
            
            return CreatedAtAction(nameof(GetReadingById), new { id = reading.Id }, reading);
        }
    }
}