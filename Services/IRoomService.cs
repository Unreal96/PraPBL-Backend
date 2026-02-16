using RoomBookingSystem.DTOs;

namespace RoomBookingSystem.Services;

public interface IRoomService
{
    Task<IEnumerable<RoomDto>> GetAllRooms();
    Task<IEnumerable<RoomDto>> GetAllRoomsForAdmin();
    Task<RoomDto?> GetRoomById(int id);
    Task<RoomDto?> CreateRoom(CreateRoomDto createRoomDto);
    Task<RoomDto?> UpdateRoom(int id, UpdateRoomDto updateRoomDto);
    Task<bool> DeleteRoom(int id);
    Task<RoomDto?> ToggleRoomStatus(int id);
}
