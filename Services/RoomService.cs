using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTOs;
using RoomBookingSystem.Models;

namespace RoomBookingSystem.Services;

public class RoomService : IRoomService
{
    private readonly AppDbContext _context;

    public RoomService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RoomDto>> GetAllRooms()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var rooms = await _context.Rooms.ToListAsync();
        var roomDtos = new List<RoomDto>();

        foreach (var room in rooms)
        {
            // Skip rooms that are manually set as unavailable
            if (!room.IsAvailable)
                continue;

            // Check if room has any Pending or Approved bookings today
            var hasActiveBookingToday = await _context.Bookings
                .AnyAsync(b => b.RoomId == room.Id
                    && (b.Status == "Approved" || b.Status == "Pending")
                    && b.StartTime.Date == today);

            // Only show rooms that are available and not booked today
            if (!hasActiveBookingToday)
            {
                roomDtos.Add(new RoomDto
                {
                    Id = room.Id,
                    Name = room.Name,
                    Description = room.Description,
                    Capacity = room.Capacity,
                    Location = room.Location,
                    Facilities = room.Facilities,
                    IsAvailable = true
                });
            }
        }

        return roomDtos;
    }

    public async Task<IEnumerable<RoomDto>> GetAllRoomsForAdmin()
    {
        var rooms = await _context.Rooms.ToListAsync();
        return rooms.Select(room => new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            Location = room.Location,
            Facilities = room.Facilities,
            IsAvailable = room.IsAvailable
        }).ToList();
    }

    public async Task<RoomDto?> GetRoomById(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return null;

        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            Location = room.Location,
            Facilities = room.Facilities,
            IsAvailable = room.IsAvailable
        };
    }

    public async Task<RoomDto?> CreateRoom(CreateRoomDto createRoomDto)
    {
        var room = new Room
        {
            Name = createRoomDto.Name,
            Description = createRoomDto.Description,
            Capacity = createRoomDto.Capacity,
            Location = createRoomDto.Location,
            Facilities = createRoomDto.Facilities
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            Location = room.Location,
            Facilities = room.Facilities,
            IsAvailable = room.IsAvailable
        };
    }

    public async Task<RoomDto?> UpdateRoom(int id, UpdateRoomDto updateRoomDto)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return null;

        room.Name = updateRoomDto.Name;
        room.Description = updateRoomDto.Description;
        room.Capacity = updateRoomDto.Capacity;
        room.Location = updateRoomDto.Location;
        room.Facilities = updateRoomDto.Facilities;
        room.IsAvailable = updateRoomDto.IsAvailable;

        await _context.SaveChangesAsync();

        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            Location = room.Location,
            Facilities = room.Facilities,
            IsAvailable = room.IsAvailable
        };
    }

    public async Task<bool> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return false;

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<RoomDto?> ToggleRoomStatus(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return null;

        room.IsAvailable = !room.IsAvailable;
        await _context.SaveChangesAsync();

        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            Location = room.Location,
            Facilities = room.Facilities,
            IsAvailable = room.IsAvailable
        };
    }
}
