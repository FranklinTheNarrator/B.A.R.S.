namespace backend.Models;

public static class TicketStatuses
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static bool IsValid(string? status) =>
        status is New or InProgress or Closed or Cancelled;
}
