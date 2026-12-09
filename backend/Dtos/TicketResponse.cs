using backend.Models;

namespace backend.Dtos;

public sealed record TicketResponse(
    int Id,
    string Number,
    string Title,
    int SiteId,
    string Description,
    string Status,
    int? AssigneeUserId)
{
    public static TicketResponse From(Ticket ticket) =>
        new(
            ticket.Id,
            ticket.Number,
            ticket.Title,
            ticket.SiteId,
            ticket.Description,
            ticket.Status,
            ticket.AssigneeUserId);
}
