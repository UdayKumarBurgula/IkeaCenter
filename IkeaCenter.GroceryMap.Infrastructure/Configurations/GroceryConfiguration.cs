using IkeaCenter.GroceryMap.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IkeaCenter.GroceryMap.Infrastructure
    .Persistence.Configurations;

public class GroceryConfiguration
    : IEntityTypeConfiguration<Grocery>
{
    public void Configure(
        EntityTypeBuilder<Grocery> builder)
    {
        // Table name and check constraint
        builder.ToTable("Groceries", table =>
        {
            table.HasCheckConstraint(
                "CK_Groceries_Quantity",
                "[Quantity] >= 0");
        });

        // Primary key
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .ValueGeneratedOnAdd();

        // Grocery code
        builder.Property(g => g.GroceryCode)
            .IsRequired()
            .HasMaxLength(30);

        // Unique grocery code
        builder.HasIndex(g => g.GroceryCode)
            .IsUnique()
            .HasDatabaseName("UX_Groceries_GroceryCode");

        // Grocery name
        builder.Property(g => g.GroceryName)
            .IsRequired()
            .HasMaxLength(150);

        // Quantity
        builder.Property(g => g.Quantity)
            .IsRequired();

        // Creation timestamp
        builder.Property(g => g.CreatedAt)
            .IsRequired()
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        // Shelf relationship
        builder.HasOne<Shelf>()
            .WithMany()
            .HasForeignKey(g => g.ShelfId)
            .OnDelete(DeleteBehavior.Restrict);

        // Initial seed data
        var createdAt = new DateTime(
            2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Grocery
            {
                Id = 1,
                GroceryCode = "GR001",
                GroceryName = "Rice 5kg",
                Quantity = 50,
                ShelfId = 1,
                CreatedAt = createdAt
            },
            new Grocery
            {
                Id = 2,
                GroceryCode = "GR002",
                GroceryName = "Sugar 1kg",
                Quantity = 100,
                ShelfId = 2,
                CreatedAt = createdAt
            },
            new Grocery
            {
                Id = 3,
                GroceryCode = "GR003",
                GroceryName = "Cooking Oil",
                Quantity = 35,
                ShelfId = 3,
                CreatedAt = createdAt
            },
            new Grocery
            {
                Id = 4,
                GroceryCode = "GR004",
                GroceryName = "Wheat Flour",
                Quantity = 75,
                ShelfId = 4,
                CreatedAt = createdAt
            });
    }
}