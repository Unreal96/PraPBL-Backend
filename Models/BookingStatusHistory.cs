using System.ComponentModel.DataAnnotations;

namespace RoomBookingSystem.Models;

public class BookingStatusHistory
{
    public int Id { get; set; }
    
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    
    [Required, MaxLength(50)]
    public string OldStatus { get; set; } = string.Empty;
    
    [Required, MaxLength(50)]
    public string NewStatus { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Reason { get; set; }
    
    public int? ChangedByUserId { get; set; }
    public User? ChangedByUser { get; set; }
    
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
