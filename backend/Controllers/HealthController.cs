using Microsoft.AspNetCore.Mvc;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("")]
public class HealthController : ControllerBase
{
    private readonly IHostEnvironment _env;
    private readonly ITicketService _ticketService;

    public HealthController(IHostEnvironment env, ITicketService ticketService)
    {
        _env = env;
        _ticketService = ticketService;
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok("ok");

    [HttpGet("info")]
    public async Task<IActionResult> Info(CancellationToken cancellationToken) => Ok(new
    {
        app = "Университетская ИТ-служба",
        environment = _env.EnvironmentName,
        lab = "ЛР10",
        ticketCount = (await _ticketService.GetAllAsync(0, true, cancellationToken)).Count
    });
}