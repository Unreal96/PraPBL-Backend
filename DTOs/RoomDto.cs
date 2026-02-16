namespace RoomBookingSystem.DTOs;

public class RoomDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public string? Facilities { get; set; }
    public bool IsAvailable { get; set; }
}

public class CreateRoomDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public string? Facilities { get; set; }
}

public class UpdateRoomDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public string? Facilities { get; set; }
    public bool IsAvailable { get; set; }
}
