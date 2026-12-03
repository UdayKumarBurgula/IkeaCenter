using IkeaCenter.GroceryMap.Application.DTOs;

namespace IkeaCenter.GroceryMap.Application.Interfaces;

public interface IGroceryMapService
{
    Task<IReadOnlyList<GroceryGridDto>> GetGridAsync(
        string? search,
        string? roomCode,
        CancellationToken cancellationToken);

    Task<GroceryGridDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ShelfDto>> GetShelvesAsync(
        CancellationToken cancellationToken);

    Task<GroceryGridDto> AddAsync(
        AddGroceryDto request,
        CancellationToken cancellationToken);
}