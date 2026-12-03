using IkeaCenter.GroceryMap.Domain.Entities;

namespace IkeaCenter.GroceryMap.Application.Interfaces;

public interface IGroceryRepository
{
    Task<IReadOnlyList<Grocery>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Grocery?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Grocery?> AddAsync(
        Grocery grocery,
        CancellationToken cancellationToken);
}