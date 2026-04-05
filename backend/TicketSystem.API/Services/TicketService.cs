using System.Text.Json;
using TicketSystem.API.DTOs;
using TicketSystem.API.Entities;
using TicketSystem.API.Interfaces;

namespace TicketSystem.API.Services;

public class TicketService(IWebHostEnvironment env, IEmailService emailService, IAiService aiService) : ITicketService
{
    private readonly string _dataPath = Path.Combine(env.ContentRootPath, "Data", "dataset.json");
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
    {
        if (!File.Exists(_dataPath))
            return [];

        var json = await File.ReadAllTextAsync(_dataPath);
        return JsonSerializer.Deserialize<List<Ticket>>(json, _jsonOptions) ?? [];
    }

    private async Task WriteAllAsync(IEnumerable<Ticket> tickets)
    {
        var json = JsonSerializer.Serialize(tickets, _jsonOptions);
        await File.WriteAllTextAsync(_dataPath, json);
    }

    public async Task<Ticket?> GetTicketByIdAsync(string ticketId)
    {
        var tickets = await GetAllTicketsAsync();
        return tickets.FirstOrDefault(ticket => ticket.Id == ticketId);
    }

    public async Task<Ticket> CreateNewTicketAsync(CreateTicketDTO dto)
    {
        var ticket = new Ticket
        {
            Name = dto.Name,
            Email = dto.Email,
            Description = dto.Description,
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Generate AI summary (best-effort — does not block ticket creation if it fails)
        ticket.Summary = await aiService.GenerateSummaryAsync(dto.Description);

        var tickets = (await GetAllTicketsAsync()).ToList();
        tickets.Add(ticket);
        await WriteAllAsync(tickets);

        await emailService.SendNewTicketEmailAsync(ticket.Email, ticket.Name, ticket.Id);

        return ticket;
    }

    public async Task<Ticket?> UpdateTicketAsync(string ticketId, UpdateTicketDTO dto)
    {
        var tickets = await GetAllTicketsAsync()!;
        var ticket = tickets.FirstOrDefault(ticket => ticket.Id == ticketId);
        if (ticket is null) return null;

        bool statusChanged = dto.Status is not null && dto.Status != ticket.Status;
        bool resolutionChanged = dto.Resolution is not null && dto.Resolution != ticket.Resolution;

        if (dto.Status is not null) ticket.Status = dto.Status;
        if (dto.Resolution is not null) ticket.Resolution = dto.Resolution;
        ticket.UpdatedAt = DateTime.UtcNow;

        await WriteAllAsync(tickets);

        if (statusChanged)
            await emailService.SendStatusChangedEmailAsync(ticket.Email, ticket.Name, ticket.Id, ticket.Status);

        if (resolutionChanged && !string.IsNullOrWhiteSpace(ticket.Resolution))
            await emailService.SendResolutionUpdatedEmailAsync(ticket.Email, ticket.Name, ticket.Id, ticket.Resolution);

        return ticket;
    }
}
