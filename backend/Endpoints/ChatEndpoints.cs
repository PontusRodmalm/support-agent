using System.ComponentModel;
using Microsoft.Extensions.AI;
using SupportAgent.Api.Services;

namespace SupportAgent.Api.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this WebApplication app)
    {
        app.MapPost("/api/chat", async (
            ChatRequest request,
            IChatClient chatClient,
            TicketService ticketService) =>
        {
            var isAdmin = string.Equals(request.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            var toolsUsed = new List<string>();

            // Verktyg som alla roller får använda
            var tools = new List<AITool>
            {
                AIFunctionFactory.Create(
                    [Description("Hämtar supportärenden från databasen. Kan filtreras på status: Open, InProgress eller Closed.")]
                    async (string? status = null) =>
                    {
                        toolsUsed.Add($"get_tickets(status={status ?? "all"})");
                        return await ticketService.GetTicketsAsync(status);
                    },
                    name: "get_tickets"
                ),
                AIFunctionFactory.Create(
                    [Description("Skapar ett nytt supportärende i databasen.")]
                    async (
                        [Description("Kort rubrik på problemet")] string title,
                        [Description("Detaljerad beskrivning av problemet")] string description,
                        [Description("Prioritet: Low, Medium eller High")] string priority = "Medium") =>
                    {
                        toolsUsed.Add($"create_ticket(title={title}, priority={priority})");
                        return await ticketService.CreateTicketAsync(title, description, priority);
                    },
                    name: "create_ticket"
                )
            };

            // Verktyg som ENDAST Admin får tillgång till
            if (isAdmin)
            {
                tools.Add(AIFunctionFactory.Create(
                    [Description("Uppdaterar status på ett befintligt supportärende (t.ex. Open, InProgress, Closed). Endast för Admin.")]
                async (
                        [Description("Ärendets numeriska ID")] int ticketId,
                        [Description("Ny status: Open, InProgress eller Closed")] string newStatus) =>
                    {
                        toolsUsed.Add($"update_ticket_status(id={ticketId}, status={newStatus})");
                        var updated = await ticketService.UpdateTicketStatusAsync(ticketId, newStatus);
                        return updated is null
                            ? $"Hittade inget ärende med ID {ticketId}."
                            : $"Ärende #{updated.Id} ({updated.Title}) har nu status {updated.Status}.";
                    },
                    name: "update_ticket_status"
                ));
            }

            var systemPrompt = $"""
                Du är en hjälpsam intern IT-supportassistent. Svara kortfattat och tydligt på svenska.
                Användarens nuvarande roll är: {(isAdmin ? "Admin" : "User")}.
                Använd dina verktyg när användaren frågar om ärenden, vill skapa ett ärende eller (om Admin) vill ändra status på ett ärende.
                Om en vanlig User ber dig ändra status på eller stänga ett ärende, förklara vänligt att det kräver Admin-behörighet.
                """;

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, systemPrompt),
                new(ChatRole.User, request.Message)
            };

            var options = new ChatOptions { Tools = tools };

            try
            {
                var response = await chatClient.GetResponseAsync(messages, options);
                return Results.Ok(new
                {
                    Reply = response.Text,
                    Role = isAdmin ? "Admin" : "User",
                    ToolsUsed = toolsUsed
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Kunde inte kontakta AI-modellen",
                    detail: ex.Message,
                    statusCode: 500
                );
            }
        });
    }
}

public record ChatRequest(string Message, string Role = "User");