using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TicketSystem.API.Interfaces;

namespace TicketSystem.API.Services;

public class SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger) : IEmailService
{
    private async Task SendEmailAsync(string toEmail, string toName, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(config["Smtp:FromName"], config["Smtp:FromEmail"]!));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        try
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(config["Smtp:Host"], int.Parse(config["Smtp:Port"]!), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(config["Smtp:Username"], config["Smtp:Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            logger.LogInformation("[EMAIL] Sent '{Subject}' to {Email}", subject, toEmail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[EMAIL] Failed to send '{Subject}' to {Email}", subject, toEmail);
        }
    }

    public Task SendNewTicketEmailAsync(string toEmail, string customerName, string ticketId) =>
        SendEmailAsync(toEmail, customerName,
            "Your ticket has been created",
            $"Dear {customerName},\n\nYour ticket #{ticketId} has been created.\nTrack it at: http://localhost:5173/tickets/{ticketId}");

    public Task SendStatusChangedEmailAsync(string toEmail, string customerName, string ticketId, string newStatus) =>
        SendEmailAsync(toEmail, customerName,
            "Your ticket status has changed",
            $"Dear {customerName},\n\nTicket #{ticketId} status changed to: {newStatus}");

    public Task SendResolutionUpdatedEmailAsync(string toEmail, string customerName, string ticketId, string resolution) =>
        SendEmailAsync(toEmail, customerName,
            "Your ticket has been resolved",
            $"Dear {customerName},\n\nTicket #{ticketId} has been resolved:\n{resolution}");
}
