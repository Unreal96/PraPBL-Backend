using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.DTOs;
using RoomBookingSystem.Services;

namespace RoomBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRooms()
    {
        var rooms = await _roomService.GetAllRooms();
        return Ok(rooms);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllRoomsForAdmin()
    {
        var rooms = await _roomService.GetAllRoomsForAdmin();
        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoomById(int id)
    {
        var room = await _roomService.GetRoomById(id);
        if (room == null)
            return NotFound(new { message = "Ruangan tidak ditemukan" });

        return Ok(room);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto createRoomDto)
    {
        var room = await _roomService.CreateRoom(createRoomDto);
        return CreatedAtAction(nameof(GetRoomById), new { id = room!.Id }, room);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomDto updateRoomDto)
    {
        var room = await _roomService.UpdateRoom(id, updateRoomDto);
        if (room == null)
            return NotFound(new { message = "Ruangan tidak ditemukan" });

        return Ok(room);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var result = await _roomService.DeleteRoom(id);
        if (!result)
            return NotFound(new { message = "Ruangan tidak ditemukan" });

        return NoContent();
    }

    [HttpPut("{id}/toggle-status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleRoomStatus(int id)
    {
        var room = await _roomService.ToggleRoomStatus(id);
        if (room == null)
            return NotFound(new { message = "Ruangan tidak ditemukan" });

        return Ok(room);
    }
}
