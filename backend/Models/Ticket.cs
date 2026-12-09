namespace backend.Models;

public sealed class Ticket
{
    public int Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public int SiteId { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = TicketStatuses.New;

    public DateTimeOffset CreatedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public int? AssigneeUserId { get; set; }

    public Site? Site { get; set; }

    public User? CreatedByUser { get; set; }

    public User? AssigneeUser { get; set; }
}
