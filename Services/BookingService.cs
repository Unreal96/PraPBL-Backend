using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Data;
using RoomBookingSystem.DTOs;
using RoomBookingSystem.Models;

namespace RoomBookingSystem.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookingDto>> GetAllBookings()
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .Select(b => new BookingDto
            {
                Id = b.Id,
                UserId = b.UserId,
                UserName = b.User.FullName,
                RoomId = b.RoomId,
                RoomName = b.Room.Name,
                Purpose = b.Purpose,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = b.Status,
                Notes = b.Notes,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<BookingDto>> GetUserBookings(int userId)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .Where(b => b.UserId == userId)
            .Select(b => new BookingDto
            {
                Id = b.Id,
                UserId = b.UserId,
                UserName = b.User.FullName,
                RoomId = b.RoomId,
                RoomName = b.Room.Name,
                Purpose = b.Purpose,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = b.Status,
                Notes = b.Notes,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BookingDto?> GetBookingById(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = booking.User.FullName,
            RoomId = booking.RoomId,
            RoomName = booking.Room.Name,
            Purpose = booking.Purpose,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            Status = booking.Status,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<BookingDto?> CreateBooking(int userId, CreateBookingDto createBookingDto)
    {
        // Check if room exists
        var room = await _context.Rooms.FindAsync(createBookingDto.RoomId);
        if (room == null || !room.IsAvailable) return null;

        // Check for conflicting bookings
        var hasConflict = await _context.Bookings
            .AnyAsync(b => b.RoomId == createBookingDto.RoomId
                && b.Status != "Rejected" && b.Status != "Cancelled"
                && ((createBookingDto.StartTime >= b.StartTime && createBookingDto.StartTime < b.EndTime)
                    || (createBookingDto.EndTime > b.StartTime && createBookingDto.EndTime <= b.EndTime)
                    || (createBookingDto.StartTime <= b.StartTime && createBookingDto.EndTime >= b.EndTime)));

        if (hasConflict) return null;

        var booking = new Booking
        {
            UserId = userId,
            RoomId = createBookingDto.RoomId,
            Purpose = createBookingDto.Purpose,
            StartTime = createBookingDto.StartTime,
            EndTime = createBookingDto.EndTime,
            Notes = createBookingDto.Notes,
            Status = "Pending"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var user = await _context.Users.FindAsync(userId);
        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = user?.FullName ?? "",
            RoomId = booking.RoomId,
            RoomName = room.Name,
            Purpose = booking.Purpose,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            Status = booking.Status,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<BookingDto?> UpdateBookingStatus(int id, UpdateBookingStatusDto statusDto, int? changedByUserId = null)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        var oldStatus = booking.Status;
        booking.Status = statusDto.Status;

        // Log status change to history
        var statusHistory = new BookingStatusHistory
        {
            BookingId = booking.Id,
            OldStatus = oldStatus,
            NewStatus = statusDto.Status,
            Reason = statusDto.Reason,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow
        };

        _context.BookingStatusHistory.Add(statusHistory);
        await _context.SaveChangesAsync();

        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = booking.User.FullName,
            RoomId = booking.RoomId,
            RoomName = booking.Room.Name,
            Purpose = booking.Purpose,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            Status = booking.Status,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<BookingDto?> ApproveBooking(int id, int adminUserId, string? reason = null)
    {
        return await UpdateBookingStatus(id, new UpdateBookingStatusDto
        {
            Status = "Approved",
            Reason = reason
        }, adminUserId);
    }

    public async Task<BookingDto?> RejectBooking(int id, int adminUserId, string? reason = null)
    {
        return await UpdateBookingStatus(id, new UpdateBookingStatusDto
        {
            Status = "Rejected",
            Reason = reason
        }, adminUserId);
    }

    public async Task<BookingDto?> CancelBooking(int id, int userId, string? reason = null)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        // Only the user who created the booking can cancel it
        if (booking.UserId != userId) return null;

        // Can only cancel if status is Pending or Approved
        if (booking.Status != "Pending" && booking.Status != "Approved") return null;

        return await UpdateBookingStatus(id, new UpdateBookingStatusDto
        {
            Status = "Cancelled",
            Reason = reason
        }, userId);
    }

    public async Task<BookingDto?> UpdateBooking(int id, UpdateBookingDto updateBookingDto)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        // Update fields if provided
        if (updateBookingDto.Purpose != null)
            booking.Purpose = updateBookingDto.Purpose;
        if (updateBookingDto.StartTime.HasValue)
            booking.StartTime = updateBookingDto.StartTime.Value;
        if (updateBookingDto.EndTime.HasValue)
            booking.EndTime = updateBookingDto.EndTime.Value;
        if (updateBookingDto.Notes != null)
            booking.Notes = updateBookingDto.Notes;

        await _context.SaveChangesAsync();

        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = booking.User.FullName,
            RoomId = booking.RoomId,
            RoomName = booking.Room.Name,
            Purpose = booking.Purpose,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            Status = booking.Status,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<bool> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return false;

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<BookingDto>> SearchAndFilterBookings(BookingFilterDto filter)
    {
        var query = _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Room)
            .AsQueryable();

        // Filter by status
        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(b => b.Status == filter.Status);
        }

        // Filter by room
        if (filter.RoomId.HasValue)
        {
            query = query.Where(b => b.RoomId == filter.RoomId.Value);
        }

        // Filter by user
        if (filter.UserId.HasValue)
        {
            query = query.Where(b => b.UserId == filter.UserId.Value);
        }

        // Filter by date range
        if (filter.StartDate.HasValue)
        {
            query = query.Where(b => b.StartTime >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(b => b.EndTime <= filter.EndDate.Value);
        }

        // Search term (search in purpose, room name, or user name)
        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            var searchLower = filter.SearchTerm.ToLower();
            query = query.Where(b =>
                b.Purpose.ToLower().Contains(searchLower) ||
                b.Room.Name.ToLower().Contains(searchLower) ||
                b.User.FullName.ToLower().Contains(searchLower));
        }

        // Sorting
        if (!string.IsNullOrEmpty(filter.SortBy))
        {
            var isDescending = filter.SortOrder?.ToLower() == "desc";

            query = filter.SortBy.ToLower() switch
            {
                "starttime" => isDescending ? query.OrderByDescending(b => b.StartTime) : query.OrderBy(b => b.StartTime),
                "endtime" => isDescending ? query.OrderByDescending(b => b.EndTime) : query.OrderBy(b => b.EndTime),
                "status" => isDescending ? query.OrderByDescending(b => b.Status) : query.OrderBy(b => b.Status),
                "createdat" => isDescending ? query.OrderByDescending(b => b.CreatedAt) : query.OrderBy(b => b.CreatedAt),
                "roomname" => isDescending ? query.OrderByDescending(b => b.Room.Name) : query.OrderBy(b => b.Room.Name),
                "username" => isDescending ? query.OrderByDescending(b => b.User.FullName) : query.OrderBy(b => b.User.FullName),
                _ => query.OrderByDescending(b => b.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(b => b.CreatedAt);
        }

        return await query.Select(b => new BookingDto
        {
            Id = b.Id,
            UserId = b.UserId,
            UserName = b.User.FullName,
            RoomId = b.RoomId,
            RoomName = b.Room.Name,
            Purpose = b.Purpose,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            Status = b.Status,
            Notes = b.Notes,
            CreatedAt = b.CreatedAt
        }).ToListAsync();
    }

    public async Task<IEnumerable<BookingStatusHistoryDto>> GetBookingStatusHistory(int bookingId)
    {
        return await _context.BookingStatusHistory
            .Include(h => h.ChangedByUser)
            .Where(h => h.BookingId == bookingId)
            .OrderByDescending(h => h.ChangedAt)
            .Select(h => new BookingStatusHistoryDto
            {
                Id = h.Id,
                BookingId = h.BookingId,
                OldStatus = h.OldStatus,
                NewStatus = h.NewStatus,
                Reason = h.Reason,
                ChangedByUserId = h.ChangedByUserId,
                ChangedByUserName = h.ChangedByUser != null ? h.ChangedByUser.FullName : null,
                ChangedAt = h.ChangedAt
            }).ToListAsync();
    }
}
