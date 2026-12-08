
using Microsoft.EntityFrameworkCore;
using SupportAgent.Api.Data;
using SupportAgent.Api.Models;
using SupportAgent.Api.Endpoints;
using SupportAgent.Api.Services;
using Microsoft.Extensions.AI;
using Google.GenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=support.db"));
builder.Services.AddScoped<TicketService>();

var geminiApiKey = builder.Configuration["Gemini:ApiKey"]
    ?? throw new InvalidOperationException("Gemini:ApiKey saknas i User Secrets.");

var geminiClient = new Client(apiKey: geminiApiKey);

builder.Services.AddChatClient(
    geminiClient.AsIChatClient("gemini-3.5-flash-lite")
).UseFunctionInvocation();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Tickets.AnyAsync())
    {
        db.Tickets.AddRange(
            new Ticket
            {
                Title = "VPN kopplar ner vid hemarbete",
                Description = "Användaren tappar anslutningen till företagets VPN var 15:e minut.",
                Status = "Open",
                Priority = "High",
                CreatedBy = "anna.lind@foretag.se"
            },
            new Ticket
            {
                Title = "Behörighet till ekonomimapp på SharePoint",
                Description = "Behöver läsbehörighet till Q4-rapporterna.",
                Status = "InProgress",
                Priority = "Medium",
                CreatedBy = "erik.svensson@foretag.se"
            },
            new Ticket
            {
                Title = "Skrivaren på plan 2 har slut på toner",
                Description = "Svart toner behöver bytas i skrivaren vid kaffemaskinen.",
                Status = "Closed",
                Priority = "Low",
                CreatedBy = "maria.berg@foretag.se"
            }
        );
        await db.SaveChangesAsync();
    }
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AngularFrontend");
app.MapTicketEndpoints();
app.MapChatEndpoints();
app.Run();
