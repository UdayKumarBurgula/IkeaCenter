using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Domain.Entities;

namespace IkeaCenter.GroceryMap.Infrastructure.Repositories;

public class GroceryRepository : IGroceryRepository
{
    private readonly object _syncLock = new();

    private readonly List<Grocery> _groceries = new()
    {
        new Grocery
        {
            Id = 1,
            GroceryCode = "GR001",
            GroceryName = "Rice 5kg",
            Quantity = 50,
            ShelfId = 1
        },
        new Grocery
        {
            Id = 2,
            GroceryCode = "GR002",
            GroceryName = "Sugar 1kg",
            Quantity = 100,
            ShelfId = 2
        },
        new Grocery
        {
            Id = 3,
            GroceryCode = "GR003",
            GroceryName = "Cooking Oil",
            Quantity = 35,
            ShelfId = 3
        },
        new Grocery
        {
            Id = 4,
            GroceryCode = "GR004",
            GroceryName = "Wheat Flour",
            Quantity = 75,
            ShelfId = 4
        }
    };

    public Task<IReadOnlyList<Grocery>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncLock)
        {
            return Task.FromResult<IReadOnlyList<Grocery>>(
                _groceries.ToList());
        }
    }

    public Task<Grocery?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncLock)
        {
            var grocery = _groceries
                .FirstOrDefault(g => g.Id == id);

            return Task.FromResult(grocery);
        }
    }

    public Task<Grocery?> AddAsync(
        Grocery grocery,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncLock)
        {
            var exists = _groceries.Any(g =>
                string.Equals(
                    g.GroceryCode,
                    grocery.GroceryCode,
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                return Task.FromResult<Grocery?>(null);
            }

            grocery.Id = _groceries.Count == 0
                ? 1
                : _groceries.Max(g => g.Id) + 1;

            _groceries.Add(grocery);

            return Task.FromResult<Grocery?>(grocery);
        }
    }
}