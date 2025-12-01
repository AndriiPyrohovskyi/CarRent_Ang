using System.Security.Claims;
using CarRent.Application.DTOs;
using CarRent.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RentalsController : ControllerBase
{
    private readonly RentalService _rentalService;

    public RentalsController(RentalService rentalService)
    {
        _rentalService = rentalService;
    }

    /// <summary>
    /// Get all rentals (Admin only)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllRentals()
    {
        try
        {
            var rentals = await _rentalService.GetAllRentalsAsync();
            return Ok(rentals);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get current user's rentals
    /// </summary>
    [HttpGet("my-rentals")]
    public async Task<IActionResult> GetMyRentals()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            var userId = int.Parse(userIdClaim);
            var rentals = await _rentalService.GetUserRentalsAsync(userId);
            return Ok(rentals);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get rental by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRentalById(int id)
    {
        try
        {
            var rental = await _rentalService.GetRentalByIdAsync(id);
            if (rental == null)
                return NotFound(new { error = "Rental not found" });

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            // Only allow user to see their own rentals unless they're admin
            if (userRole != "Admin" && rental.UserId.ToString() != userIdClaim)
                return Forbid();

            return Ok(rental);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new rental
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateRental([FromBody] CreateRentalDto dto)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            var userId = int.Parse(userIdClaim);
            var rental = await _rentalService.CreateRentalAsync(userId, dto);
            return CreatedAtAction(nameof(GetRentalById), new { id = rental.Id }, rental);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Complete a rental
    /// </summary>
    [HttpPut("{id}/complete")]
    public async Task<IActionResult> CompleteRental(int id)
    {
        try
        {
            var rental = await _rentalService.GetRentalByIdAsync(id);
            if (rental == null)
                return NotFound(new { error = "Rental not found" });

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Only allow user to complete their own rentals unless they're admin
            if (userRole != "Admin" && rental.UserId.ToString() != userIdClaim)
                return Forbid();

            var completedRental = await _rentalService.CompleteRentalAsync(id);
            return Ok(completedRental);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Cancel a rental
    /// </summary>
    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelRental(int id)
    {
        try
        {
            var rental = await _rentalService.GetRentalByIdAsync(id);
            if (rental == null)
                return NotFound(new { error = "Rental not found" });

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Only allow user to cancel their own rentals unless they're admin
            if (userRole != "Admin" && rental.UserId.ToString() != userIdClaim)
                return Forbid();

            var cancelledRental = await _rentalService.CancelRentalAsync(id);
            return Ok(cancelledRental);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
