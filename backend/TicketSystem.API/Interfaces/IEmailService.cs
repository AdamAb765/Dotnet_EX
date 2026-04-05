namespace TicketSystem.API.Interfaces;

public interface IEmailService
{
    Task SendNewTicketEmailAsync(string toEmail, string customerName, string ticketId);
    Task SendStatusChangedEmailAsync(string toEmail, string customerName, string ticketId, string newStatus);
    Task SendResolutionUpdatedEmailAsync(string toEmail, string customerName, string ticketId, string resolution);
}
