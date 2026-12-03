namespace IkeaCenter.GroceryMap.Domain.Entities;

public class Shelf
{
    public int Id { get; set; }

    public string RoomCode { get; set; } = string.Empty;

    public string RackCode { get; set; } = string.Empty;

    public string ShelfCode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}