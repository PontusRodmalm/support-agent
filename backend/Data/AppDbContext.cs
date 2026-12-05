using Microsoft.EntityFrameworkCore;
using SupportAgent.Api.Models;

namespace SupportAgent.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
}