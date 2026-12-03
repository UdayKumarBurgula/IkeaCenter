namespace IkeaCenter.GroceryMap.Domain.Entities;

public class Grocery
{
    public int Id { get; set; }

    public string GroceryCode { get; set; } = string.Empty;

    public string GroceryName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int ShelfId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}