using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public sealed class ChangeTicketStatusRequest
{
    [Required]
    public string Status { get; init; } = string.Empty;
}
