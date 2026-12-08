using Microsoft.EntityFrameworkCore;
using SupportAgent.Api.Data;
using SupportAgent.Api.Models;

namespace SupportAgent.Api.Services;

public class TicketService(AppDbContext db)
{
    public async Task<List<Ticket>> GetTicketsAsync(string? status = null)
    {
        var query = db.Tickets.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status.ToLower() == status.ToLower());
        }

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket> CreateTicketAsync(
        string title,
        string description,
        string priority = "Medium",
        string createdBy = "user@foretag.se")

    {
        var ticket = new Ticket
        {
            Title = title,
            Description = description,
            Priority = priority,
            Status = "Open",
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return ticket;
    }

    public async Task<Ticket?> UpdateTicketStatusAsync(int id, string newStatus)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return null;

        ticket.Status = newStatus;
        await db.SaveChangesAsync();

        return ticket;
    }
}