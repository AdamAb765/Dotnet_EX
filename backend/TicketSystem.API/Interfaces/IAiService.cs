namespace TicketSystem.API.Interfaces;

public interface IAiService
{
    Task<string?> GenerateSummaryAsync(string description);
}
