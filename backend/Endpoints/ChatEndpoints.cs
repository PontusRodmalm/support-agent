using Microsoft.Extensions.AI;

namespace SupportAgent.Api.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this WebApplication app)
    {
        app.MapPost("/api/chat", async (ChatRequest request, IChatClient chatClient) =>
        {
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, "Du är en hjälpsam intern IT-supportassistent. Svara kortfattat på svenska."),
                new(ChatRole.User, request.Message)
            };

            var response = await chatClient.GetResponseAsync(messages);

            return Results.Ok(new
            {
                Reply = response.Text,
                Role = request.Role
            });
        });
    }
}

public record ChatRequest(string Message, string Role = "User");