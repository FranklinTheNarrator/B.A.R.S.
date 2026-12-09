using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    Task<IReadOnlyList<Ticket>> GetAllAsync(
        int currentUserId,
        bool isSysAdmin,
        CancellationToken cancellationToken);

    Task<Ticket?> GetByIdAsync(
        int id,
        int currentUserId,
        bool isSysAdmin,
        CancellationToken cancellationToken);

    Task<Ticket?> CreateAsync(
        CreateTicketRequest request,
        int currentUserId,
        CancellationToken cancellationToken);

    Task<Ticket?> AssignAsync(int id, int assigneeUserId, CancellationToken cancellationToken);

    Task<TicketStatusUpdateResult> UpdateStatusAsync(
        int id,
        string status,
        int currentUserId,
        CancellationToken cancellationToken);
}