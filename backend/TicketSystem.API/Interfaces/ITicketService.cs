using TicketSystem.API.DTOs;
using TicketSystem.API.Entities;

namespace TicketSystem.API.Interfaces;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllTicketsAsync();
    Task<Ticket?> GetTicketByIdAsync(string id);
    Task<Ticket> CreateNewTicketAsync(CreateTicketDTO dto);
    Task<Ticket?> UpdateTicketAsync(string id, UpdateTicketDTO dto);
}
