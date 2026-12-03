using IkeaCenter.GroceryMap.Application.DTOs;
using IkeaCenter.GroceryMap.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IkeaCenter.GroceryMap.API.Controllers;

[ApiController]
[Route("api/grocerymap")]
public class GroceryMapController : ControllerBase
{
    private readonly IGroceryMapService _service;

    public GroceryMapController(
        IGroceryMapService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetGrid(
        [FromQuery] string? search,
        [FromQuery] string? roomCode,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetGridAsync(
            search, roomCode, cancellationToken);

        return Ok(new
        {
            data = result,
            totalCount = result.Count,
            message = "Records retrieved successfully.",
            success = true
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(
            id, cancellationToken);

        if (result is null)
        {
            return NotFound(new
            {
                message = "Grocery record not found.",
                success = false
            });
        }

        return Ok(new
        {
            data = result,
            success = true
        });
    }

    [HttpGet("shelves")]
    public async Task<IActionResult> GetShelves(
        CancellationToken cancellationToken)
    {
        var result = await _service.GetShelvesAsync(
            cancellationToken);

        return Ok(new
        {
            data = result,
            success = true
        });
    }

    [HttpPost]
    public async Task<IActionResult> Add(
        [FromBody] AddGroceryDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.AddAsync(
                request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                new
                {
                    data = result,
                    message = "Grocery added successfully.",
                    success = true
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message,
                success = false
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message,
                success = false
            });
        }
    }
}