using CarRent.Application.DTOs;
using CarRent.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarsController : ControllerBase
{
    private readonly CarService _carService;

    public CarsController(CarService carService)
    {
        _carService = carService;
    }

    /// <summary>
    /// Get all cars
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllCars()
    {
        try
        {
            var cars = await _carService.GetAllCarsAsync();
            return Ok(cars);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get available cars
    /// </summary>
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableCars()
    {
        try
        {
            var cars = await _carService.GetAvailableCarsAsync();
            return Ok(cars);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get car by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCarById(int id)
    {
        try
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
                return NotFound(new { error = "Car not found" });

            return Ok(car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get cars by category
    /// </summary>
    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetCarsByCategory(int categoryId)
    {
        try
        {
            var cars = await _carService.GetCarsByCategoryAsync(categoryId);
            return Ok(cars);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Add a new car (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddCar([FromBody] CreateCarDto dto)
    {
        try
        {
            var car = await _carService.AddCarAsync(dto);
            return CreatedAtAction(nameof(GetCarById), new { id = car.Id }, car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update a car (Admin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCar(int id, [FromBody] UpdateCarDto dto)
    {
        try
        {
            var car = await _carService.UpdateCarAsync(id, dto);
            return Ok(car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a car (Admin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCar(int id)
    {
        try
        {
            await _carService.DeleteCarAsync(id);
            return Ok(new { message = "Car deleted successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
