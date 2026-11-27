using Microsoft.EntityFrameworkCore;
using WALID_DEVBOX.Models;

namespace WALID_DEVBOX.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Claim> Claims { get; set; }
}