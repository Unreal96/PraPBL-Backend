namespace RoomBookingSystem.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBookingDto
{
    public int RoomId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Notes { get; set; }
}

public class UpdateBookingDto
{
    public string? Purpose { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Notes { get; set; }
}

public class UpdateBookingStatusDto
{
    public string Status { get; set; } = string.Empty; // Approved, Rejected, Cancelled
    public string? Reason { get; set; }
}

// DTO for filtering and searching bookings
public class BookingFilterDto
{
    public string? Status { get; set; }
    public int? RoomId { get; set; }
    public int? UserId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? SearchTerm { get; set; } // Search in purpose, room name, user name
    public string? SortBy { get; set; } // Example: "StartTime", "Status", "CreatedAt"
    public string? SortOrder { get; set; } // "asc" or "desc"
}

// DTO for booking status history
public class BookingStatusHistoryDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public int? ChangedByUserId { get; set; }
    public string? ChangedByUserName { get; set; }
    public DateTime ChangedAt { get; set; }
}
