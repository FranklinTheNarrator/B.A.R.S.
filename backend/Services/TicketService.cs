using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public sealed class TicketService(AppDbContext dbContext) : ITicketService
{
    public async Task<IReadOnlyList<Ticket>> GetAllAsync(
        int currentUserId,
        bool isSysAdmin,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Tickets.AsNoTracking();
        if (!isSysAdmin)
        {
            query = query.Where(ticket => ticket.CreatedByUserId == currentUserId);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetByIdAsync(
        int id,
        int currentUserId,
        bool isSysAdmin,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Tickets.AsNoTracking()
            .Where(ticket => ticket.Id == id);
        if (!isSysAdmin)
        {
            query = query.Where(ticket => ticket.CreatedByUserId == currentUserId);
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Ticket?> CreateAsync(
        CreateTicketRequest request,
        int currentUserId,
        CancellationToken cancellationToken)
    {
        var siteExists = await dbContext.Sites
            .AnyAsync(site => site.Id == request.SiteId, cancellationToken);
        if (!siteExists)
        {
            return null;
        }

        var ticket = new Ticket
        {
            Number = $"IT-{Guid.NewGuid():N}",
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = TicketStatuses.New,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedByUserId = currentUserId
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task<Ticket?> AssignAsync(
        int id,
        int assigneeUserId,
        CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
        {
            return null;
        }

        var isSysAdmin = await dbContext.Users
            .AnyAsync(
                user => user.Id == assigneeUserId && user.Role == UserRoles.SysAdmin,
                cancellationToken);
        if (!isSysAdmin)
        {
            return null;
        }

        ticket.AssigneeUserId = assigneeUserId;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task<TicketStatusUpdateResult> UpdateStatusAsync(
        int id,
        string status,
        int currentUserId,
        CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
        {
            return new(TicketStatusUpdateOutcome.NotFound);
        }

        if (status == TicketStatuses.InProgress && ticket.AssigneeUserId is null)
        {
            return new(TicketStatusUpdateOutcome.AssigneeRequired);
        }

        if (ticket.AssigneeUserId != currentUserId)
        {
            return new(TicketStatusUpdateOutcome.Forbidden);
        }

        ticket.Status = status;
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(TicketStatusUpdateOutcome.Updated, ticket);
    }
}
