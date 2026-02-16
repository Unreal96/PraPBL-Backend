using RoomBookingSystem.DTOs;

namespace RoomBookingSystem.Services;

public interface IBookingService
{
    Task<IEnumerable<BookingDto>> GetAllBookings();
    Task<IEnumerable<BookingDto>> GetUserBookings(int userId);
    Task<BookingDto?> GetBookingById(int id);
    Task<BookingDto?> CreateBooking(int userId, CreateBookingDto createBookingDto);
    Task<BookingDto?> UpdateBooking(int id, UpdateBookingDto updateBookingDto);
    Task<BookingDto?> UpdateBookingStatus(int id, UpdateBookingStatusDto statusDto, int? changedByUserId = null);
    Task<BookingDto?> ApproveBooking(int id, int adminUserId, string? reason = null);
    Task<BookingDto?> RejectBooking(int id, int adminUserId, string? reason = null);
    Task<BookingDto?> CancelBooking(int id, int userId, string? reason = null);
    Task<bool> DeleteBooking(int id);
    Task<IEnumerable<BookingDto>> SearchAndFilterBookings(BookingFilterDto filter);
    Task<IEnumerable<BookingStatusHistoryDto>> GetBookingStatusHistory(int bookingId);
}
