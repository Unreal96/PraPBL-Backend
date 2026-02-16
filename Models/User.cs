using System.ComponentModel.DataAnnotations;

namespace RoomBookingSystem.Models;

public class User
{
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    
    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string Role { get; set; } = "User"; // User, Admin
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
