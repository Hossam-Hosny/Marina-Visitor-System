using Microsoft.EntityFrameworkCore;

namespace VisitorManagementSystem.Models.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Visitor> Visitors { get; set; }
}
