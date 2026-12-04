using IkeaCenter.GroceryMap.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IkeaCenter.GroceryMap.Infrastructure
    .Persistence.Configurations;

public class ShelfConfiguration
    : IEntityTypeConfiguration<Shelf>
{
    public void Configure(
        EntityTypeBuilder<Shelf> builder)
    {
        builder.ToTable("Shelves");

        // Primary key
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        // Room
        builder.Property(s => s.RoomCode)
            .IsRequired()
            .HasMaxLength(20);

        // Rack
        builder.Property(s => s.RackCode)
            .IsRequired()
            .HasMaxLength(20);

        // Shelf
        builder.Property(s => s.ShelfCode)
            .IsRequired()
            .HasMaxLength(20);

        // Active status
        builder.Property(s => s.IsActive)
            .IsRequired();

        // Composite unique index
        builder.HasIndex(s => new
        {
            s.RoomCode,
            s.RackCode,
            s.ShelfCode
        })
        .IsUnique()
        .HasDatabaseName(
            "UX_Shelves_Room_Rack_Shelf");

        // Initial seed data
        builder.HasData(
            new Shelf
            {
                Id = 1,
                RoomCode = "RM01",
                RackCode = "RK01",
                ShelfCode = "SH01",
                IsActive = true
            },
            new Shelf
            {
                Id = 2,
                RoomCode = "RM01",
                RackCode = "RK01",
                ShelfCode = "SH02",
                IsActive = true
            },
            new Shelf
            {
                Id = 3,
                RoomCode = "RM01",
                RackCode = "RK02",
                ShelfCode = "SH01",
                IsActive = true
            },
            new Shelf
            {
                Id = 4,
                RoomCode = "RM02",
                RackCode = "RK01",
                ShelfCode = "SH01",
                IsActive = true
            });
    }
}