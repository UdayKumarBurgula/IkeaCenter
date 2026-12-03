using IkeaCenter.GroceryMap.Application.DTOs;
using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Domain.Entities;

namespace IkeaCenter.GroceryMap.Application.Services;

public class GroceryMapService : IGroceryMapService
{
    private readonly IGroceryRepository _groceryRepository;
    private readonly IShelfRepository _shelfRepository;

    public GroceryMapService(
        IGroceryRepository groceryRepository,
        IShelfRepository shelfRepository)
    {
        _groceryRepository = groceryRepository;
        _shelfRepository = shelfRepository;
    }

    public async Task<IReadOnlyList<GroceryGridDto>> GetGridAsync(
        string? search,
        string? roomCode,
        CancellationToken cancellationToken)
    {
        var groceries = await _groceryRepository
            .GetAllAsync(cancellationToken);

        var shelves = await _shelfRepository
            .GetAllAsync(cancellationToken);

        var query =
            from grocery in groceries
            join shelf in shelves
                on grocery.ShelfId equals shelf.Id
            select MapToDto(grocery, shelf);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(g =>
                g.GroceryCode.Contains(
                    search, StringComparison.OrdinalIgnoreCase)
                ||
                g.GroceryName.Contains(
                    search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(roomCode))
        {
            query = query.Where(g =>
                string.Equals(
                    g.RoomCode,
                    roomCode,
                    StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(g => g.Id).ToList();
    }

    public async Task<GroceryGridDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var grocery = await _groceryRepository
            .GetByIdAsync(id, cancellationToken);

        if (grocery is null)
            return null;

        var shelf = await _shelfRepository
            .GetByIdAsync(grocery.ShelfId, cancellationToken);

        return shelf is null
            ? null
            : MapToDto(grocery, shelf);
    }

    public async Task<IReadOnlyList<ShelfDto>> GetShelvesAsync(
        CancellationToken cancellationToken)
    {
        var shelves = await _shelfRepository
            .GetAllAsync(cancellationToken);

        return shelves
            .Where(s => s.IsActive)
            .Select(s => new ShelfDto
            {
                Id = s.Id,
                RoomCode = s.RoomCode,
                RackCode = s.RackCode,
                ShelfCode = s.ShelfCode,
                DisplayName =
                    $"{s.RoomCode}-{s.RackCode}-{s.ShelfCode}"
            })
            .ToList();
    }

    public async Task<GroceryGridDto> AddAsync(
        AddGroceryDto request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.GroceryCode)
            || string.IsNullOrWhiteSpace(request.GroceryName))
        {
            throw new ArgumentException(
                "Grocery code and name are required.");
        }

        if (request.Quantity < 0)
        {
            throw new ArgumentException(
                "Quantity cannot be negative.");
        }

        var shelf = await _shelfRepository
            .GetByIdAsync(request.ShelfId, cancellationToken);

        if (shelf is null || !shelf.IsActive)
        {
            throw new ArgumentException(
                "Please select a valid active shelf.");
        }

        var grocery = new Grocery
        {
            GroceryCode = request.GroceryCode.Trim().ToUpperInvariant(),
            GroceryName = request.GroceryName.Trim(),
            Quantity = request.Quantity,
            ShelfId = request.ShelfId,
            CreatedAt = DateTime.UtcNow
        };

        var savedGrocery = await _groceryRepository
            .AddAsync(grocery, cancellationToken);

        if (savedGrocery is null)
        {
            throw new InvalidOperationException(
                "Grocery code already exists.");
        }

        return MapToDto(savedGrocery, shelf);
    }

    private static GroceryGridDto MapToDto(
        Grocery grocery, Shelf shelf)
    {
        return new GroceryGridDto
        {
            Id = grocery.Id,
            GroceryCode = grocery.GroceryCode,
            GroceryName = grocery.GroceryName,
            Quantity = grocery.Quantity,
            ShelfId = grocery.ShelfId,
            RoomCode = shelf.RoomCode,
            RackCode = shelf.RackCode,
            ShelfCode = shelf.ShelfCode
        };
    }
}