using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.DTOs;
using RoomBookingSystem.Services;
using System.Security.Claims;

namespace RoomBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllBookings()
    {
        var bookings = await _bookingService.GetAllBookings();
        return Ok(bookings);
    }

    [HttpGet("my-bookings")]
    [Authorize]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var bookings = await _bookingService.GetUserBookings(userId);
        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById(int id)
    {
        var booking = await _bookingService.GetBookingById(id);
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        return Ok(booking);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto createBookingDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await _bookingService.CreateBooking(userId, createBookingDto);
        
        if (booking == null)
            return BadRequest(new { message = "Ruangan tidak tersedia atau sudah dibooking pada waktu tersebut" });

        return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] UpdateBookingDto updateBookingDto)
    {
        var booking = await _bookingService.UpdateBooking(id, updateBookingDto);
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        return Ok(booking);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] UpdateBookingStatusDto statusDto)
    {
        // Try to get the current user's ID if authenticated
        int? changedByUserId = null;
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim, out int userId))
        {
            changedByUserId = userId;
        }

        var booking = await _bookingService.UpdateBookingStatus(id, statusDto, changedByUserId);
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        return Ok(booking);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _bookingService.GetBookingById(id);
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        var result = await _bookingService.DeleteBooking(id);
        return NoContent();
    }

    [HttpPost("search")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchBookings([FromBody] BookingFilterDto filter)
    {
        var bookings = await _bookingService.SearchAndFilterBookings(filter);
        return Ok(bookings);
    }

    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetBookingHistory(int id)
    {
        var history = await _bookingService.GetBookingStatusHistory(id);
        return Ok(history);
    }

    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveBooking(int id, [FromBody] ApprovalDto approvalDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await _bookingService.ApproveBooking(id, userId, approvalDto.Reason);
        
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        return Ok(booking);
    }

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RejectBooking(int id, [FromBody] ApprovalDto approvalDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await _bookingService.RejectBooking(id, userId, approvalDto.Reason);
        
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan" });

        return Ok(booking);
    }

    [HttpPost("{id}/cancel")]
    [Authorize]
    public async Task<IActionResult> CancelBooking(int id, [FromBody] ApprovalDto approvalDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await _bookingService.CancelBooking(id, userId, approvalDto.Reason);
        
        if (booking == null)
            return NotFound(new { message = "Peminjaman tidak ditemukan atau Anda tidak memiliki akses" });

        return Ok(booking);
    }
}

public class ApprovalDto
{
    public string? Reason { get; set; }
}
