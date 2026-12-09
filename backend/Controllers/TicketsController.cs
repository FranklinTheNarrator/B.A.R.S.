using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public sealed class TicketsController(ITicketService ticketService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized(ProblemDetailsFor(StatusCodes.Status401Unauthorized, "Требуется вход"));
        }

        var tickets = (await ticketService.GetAllAsync(
                currentUserId.Value,
                User.IsInRole(UserRoles.SysAdmin),
                cancellationToken))
            .Select(TicketResponse.From)
            .ToArray();

        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized(ProblemDetailsFor(StatusCodes.Status401Unauthorized, "Требуется вход"));
        }

        var ticket = await ticketService.GetByIdAsync(
            id,
            currentUserId.Value,
            User.IsInRole(UserRoles.SysAdmin),
            cancellationToken);
        return ticket is null
            ? NotFound(ProblemDetailsFor(StatusCodes.Status404NotFound, "Заявка не найдена"))
            : Ok(TicketResponse.From(ticket));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Student + "," + UserRoles.Teacher)]
    public async Task<ActionResult<TicketResponse>> Create(
        CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized(ProblemDetailsFor(StatusCodes.Status401Unauthorized, "Требуется вход"));
        }

        var ticket = await ticketService.CreateAsync(request, currentUserId.Value, cancellationToken);
        if (ticket is null)
        {
            return BadRequest(ProblemDetailsFor(
                StatusCodes.Status400BadRequest,
                "Место обслуживания не найдено"));
        }

        var response = TicketResponse.From(ticket);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, response);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = UserRoles.SysAdmin)]
    public async Task<ActionResult<TicketResponse>> Assign(
        int id,
        AssignTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await ticketService.AssignAsync(id, request.AssigneeUserId, cancellationToken);
        return ticket is null
            ? NotFound(ProblemDetailsFor(StatusCodes.Status404NotFound, "Заявка или исполнитель не найдены"))
            : Ok(TicketResponse.From(ticket));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = UserRoles.SysAdmin)]
    public async Task<ActionResult<TicketResponse>> UpdateStatus(
        int id,
        ChangeTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!TicketStatuses.IsValid(request.Status))
        {
            return BadRequest(ProblemDetailsFor(
                StatusCodes.Status400BadRequest,
                "Недопустимый статус заявки"));
        }

        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized(ProblemDetailsFor(StatusCodes.Status401Unauthorized, "Требуется вход"));
        }

        var result = await ticketService.UpdateStatusAsync(
            id,
            request.Status,
            currentUserId.Value,
            cancellationToken);
        if (result.Outcome == TicketStatusUpdateOutcome.NotFound)
        {
            return NotFound(ProblemDetailsFor(StatusCodes.Status404NotFound, "Заявка не найдена"));
        }

        if (result.Outcome == TicketStatusUpdateOutcome.AssigneeRequired)
        {
            return Conflict(ProblemDetailsFor(
                StatusCodes.Status409Conflict,
                "Назначьте исполнителя перед переводом заявки в работу"));
        }

        if (result.Outcome == TicketStatusUpdateOutcome.Forbidden)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                ProblemDetailsFor(StatusCodes.Status403Forbidden, "Заявка назначена другому исполнителю"));
        }

        return result.Ticket is { } updated
            ? Ok(TicketResponse.From(updated))
            : StatusCode(
                StatusCodes.Status500InternalServerError,
                ProblemDetailsFor(StatusCodes.Status500InternalServerError, "Не удалось обновить заявку"));
    }

    private static ProblemDetails ProblemDetailsFor(int status, string title) =>
        new()
        {
            Status = status,
            Title = title,
            Type = "about:blank"
        };

    private int? GetCurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;
}
