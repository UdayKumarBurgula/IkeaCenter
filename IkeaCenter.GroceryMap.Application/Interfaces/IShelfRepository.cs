using IkeaCenter.GroceryMap.Domain.Entities;

namespace IkeaCenter.GroceryMap.Application.Interfaces;

public interface IShelfRepository
{
    Task<IReadOnlyList<Shelf>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Shelf?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);
}