using IkeaCenter.GroceryMap.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IkeaCenter.GroceryMap.Infrastructure.Persistence;

public class GroceryMapDbContext : DbContext
{
    public GroceryMapDbContext(
        DbContextOptions<GroceryMapDbContext> options)
        : base(options)
    {
    }

    public DbSet<Grocery> Groceries => Set<Grocery>();

    public DbSet<Shelf> Shelves => Set<Shelf>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // We automatically discover all implementations of IEntityTypeConfiguration<T> from our Infrastructure assembly.
        // This keeps GroceryMapDbContext maintainable when we introduce more entities.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GroceryMapDbContext).Assembly);
    }
}