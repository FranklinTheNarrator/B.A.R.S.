using backend.Models;

namespace backend.Services;

public enum TicketStatusUpdateOutcome
{
    Updated,
    NotFound,
    AssigneeRequired,
    Forbidden
}

public sealed record TicketStatusUpdateResult(
    TicketStatusUpdateOutcome Outcome,
    Ticket? Ticket = null);
