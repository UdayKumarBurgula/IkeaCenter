using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Domain.Entities;

namespace IkeaCenter.GroceryMap.Infrastructure.Repositories;

public class ShelfRepository : IShelfRepository
{
    private readonly List<Shelf> _shelves = new()
    {
        new Shelf
        {
            Id = 1,
            RoomCode = "RM01",
            RackCode = "RK01",
            ShelfCode = "SH01"
        },
        new Shelf
        {
            Id = 2,
            RoomCode = "RM01",
            RackCode = "RK01",
            ShelfCode = "SH02"
        },
        new Shelf
        {
            Id = 3,
            RoomCode = "RM01",
            RackCode = "RK02",
            ShelfCode = "SH01"
        },
        new Shelf
        {
            Id = 4,
            RoomCode = "RM02",
            RackCode = "RK01",
            ShelfCode = "SH01"
        }
    };

    public Task<IReadOnlyList<Shelf>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<Shelf>>(
            _shelves.ToList());
    }

    public Task<Shelf?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var shelf = _shelves.FirstOrDefault(s => s.Id == id);

        return Task.FromResult(shelf);
    }
}