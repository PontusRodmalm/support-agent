using SupportAgent.Api.Services;

namespace SupportAgent.Api.Endpoints;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tickets");

        group.MapGet("/", async (string? status, TicketService ticketService) =>
        {
            var tickets = await ticketService.GetTicketsAsync(status);
            return Results.Ok(tickets);
        });

        group.MapPost("/", async (CreateTicketRequest request, TicketService ticketService) =>
        {
            var created = await ticketService.CreateTicketAsync(
                request.Title,
                request.Description,
                request.Priority ?? "Medium",
                request.CreatedBy ?? "user@foretag.se"
            );

            return Results.Created($"/api/tickets/{created.Id}", created);
        });
    }
}

public record CreateTicketRequest(
    string Title,
    string Description,
    string? Priority,
    string? CreatedBy
);

