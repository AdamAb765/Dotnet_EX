using TicketSystem.API.Interfaces;

namespace TicketSystem.API.Services;

public class MockEmailService(ILogger<MockEmailService> logger) : IEmailService
{
    public Task SendNewTicketEmailAsync(string toEmail, string customerName, string ticketId)
    {
        logger.LogInformation(
            "[EMAIL] New ticket created\nTo: {Email}\nDear {Name}, your ticket #{Id} has been created. Track it at: http://localhost:5173/tickets/{Id}",
            toEmail, customerName, ticketId, ticketId);
        return Task.CompletedTask;
    }
    
    public Task SendStatusChangedEmailAsync(string toEmail, string customerName, string ticketId, string newStatus)
    {
        logger.LogInformation(
            "[EMAIL] Ticket status updated\nTo: {Email}\nDear {Name}, ticket #{Id} status changed to: {Status}",
            toEmail, customerName, ticketId, newStatus);
        return Task.CompletedTask;
    }

    public Task SendResolutionUpdatedEmailAsync(string toEmail, string customerName, string ticketId, string resolution)
    {
        logger.LogInformation(
            "[EMAIL] Ticket resolved\nTo: {Email}\nDear {Name}, ticket #{Id} has been resolved: {Resolution}",
            toEmail, customerName, ticketId, resolution);
        return Task.CompletedTask;
    }
}
