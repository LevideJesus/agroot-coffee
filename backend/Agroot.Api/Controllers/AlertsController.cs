using Agroot.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Agroot.Api.Data;
using Microsoft.EntityFrameworkCore;


namespace Agroot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    private readonly AgrootDbContext _context;

    public AlertsController(AgrootDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alert>>> GetAlerts()
    {
        var alerts = await _context.Alerts
            .OrderByDescending(a => a.CreatedAt)
            .Take(20)
            .ToListAsync();
       return Ok(alerts);     
    }
}

