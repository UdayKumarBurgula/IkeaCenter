namespace IkeaCenter.GroceryMap.Application.DTOs;

public class GroceryGridDto
{
    public int Id { get; set; }

    public string GroceryCode { get; set; } = string.Empty;

    public string GroceryName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int ShelfId { get; set; }

    public string RoomCode { get; set; } = string.Empty;

    public string RackCode { get; set; } = string.Empty;

    public string ShelfCode { get; set; } = string.Empty;
}