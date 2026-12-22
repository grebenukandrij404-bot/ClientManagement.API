using ClientManagement.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClientManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseController : ControllerBase
{
    private readonly AppDbContext _context;

    public DatabaseController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("check")]
    public async Task<IActionResult> CheckConnection()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            if (!canConnect)
                return StatusCode(503, new { connected = false, message = "Не вдалося підключитися до бази даних" });

            return Ok(new
            {
                connected = true,
                message = "Підключення до бази даних успішне",
                database = _context.Database.GetDbConnection().Database,
                server = _context.Database.GetDbConnection().DataSource
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { connected = false, message = ex.Message });
        }
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        try
        {
            var applied = await _context.Database.GetAppliedMigrationsAsync();
            var pending = await _context.Database.GetPendingMigrationsAsync();
            var clientsCount = await _context.Clients.CountAsync();

            return Ok(new
            {
                available = true,
                clientsCount,
                appliedMigrations = applied,
                pendingMigrations = pending
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { available = false, message = ex.Message });
        }
    }
}
