using System.ComponentModel.DataAnnotations;

namespace IkeaCenter.GroceryMap.Application.DTOs;

public class AddGroceryDto
{
    [Required]
    [StringLength(30)]
    public string GroceryCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string GroceryName { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(1, int.MaxValue)]
    public int ShelfId { get; set; }
}