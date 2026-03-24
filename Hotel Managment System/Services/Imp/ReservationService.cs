using Hotel_Managment_System.Data;
using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Managment_System.Services.Repo
{
    public class ReservationService : IReservationService
    {
        private readonly AppDbContext _context;
        public ReservationService(AppDbContext context) => _context = context;

        public async Task<ApiResponse> CreateReservation(ReservationDto dto, string userId)
        {
            if (dto.RoomId <= 0)
                return new ApiResponse { Errors = "Invalid Room ID. Please provide a valid ID.", StatusCode = 400 };

            var room = await _context.Rooms.FindAsync(dto.RoomId);
            if (room == null)
                return new ApiResponse { Errors = $"Room with ID {dto.RoomId} does not exist.", StatusCode = 404 };

            if (dto.EndDate <= dto.StartDate)
                return new ApiResponse { Errors = "Checkout date must be at least one day after check-in date.", StatusCode = 400 };

            bool isOccupied = await _context.Reservations.AnyAsync(r =>
                r.RoomId == dto.RoomId &&
                r.Status != ReservationStatus.Cancelled &&
                dto.StartDate < r.EndDate && dto.EndDate > r.StartDate);

            if (isOccupied)
                return new ApiResponse { Errors = "Sorry, this room is already booked for the selected dates.", StatusCode = 400 };

            // 4. عملية الحجز
            var days = (dto.EndDate - dto.StartDate).Days;
            var reservation = new Reservation
            {
                RoomId = dto.RoomId,
                GuestId = userId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = ReservationStatus.Pending,
                TotalPrice = days * room.PricePerNight
            };

            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();

            return new ApiResponse
            {
                Data = new
                {
                    reservation.Id,
                    Status = reservation.Status.ToString(),
                    reservation.TotalPrice,
                    reservation.StartDate,
                    reservation.EndDate
                },
                StatusCode = 201
            };
        }

        public async Task<ApiResponse> UpdateReservationByStaff(int id, ReservationDto dto)
        {
            var res = await _context.Reservations.FindAsync(id);
            if (res == null) return new ApiResponse { Errors = "Reservation not found.", StatusCode = 404 };

            var room = await _context.Rooms.FindAsync(dto.RoomId);
            if (room == null) return new ApiResponse { Errors = "Room not found.", StatusCode = 404 };

            bool isOccupied = await _context.Reservations.AnyAsync(r =>
                r.RoomId == dto.RoomId &&
                r.Id != id &&
                r.Status != ReservationStatus.Cancelled &&
                dto.StartDate < r.EndDate && dto.EndDate > r.StartDate);

            if (isOccupied)
                return new ApiResponse { Errors = "Update failed: These dates are already taken by another guest.", StatusCode = 400 };

            res.RoomId = dto.RoomId;
            res.StartDate = dto.StartDate;
            res.EndDate = dto.EndDate;
            res.TotalPrice = (dto.EndDate - dto.StartDate).Days * room.PricePerNight;

            await _context.SaveChangesAsync();
            return new ApiResponse { Data = new { res.Id, Status = res.Status.ToString(), res.TotalPrice }, StatusCode = 200 };
        }

        public async Task<ApiResponse> ChangeStatusByStaff(int id, ReservationStatus status)
        {
            var res = await _context.Reservations.FindAsync(id);
            if (res == null) return new ApiResponse { Errors = "Reservation not found.", StatusCode = 404 };

            res.Status = status;
            await _context.SaveChangesAsync();
            return new ApiResponse { Data = new { Message = "Status updated successfully", NewStatus = status.ToString() }, StatusCode = 200 };
        }

        public async Task<ApiResponse> GetMyReservations(string userId)
        {
            var data = await _context.Reservations
                .Where(x => x.GuestId == userId)
                .Select(r => new {
                    r.Id,
                    r.StartDate,
                    r.EndDate,
                    Status = r.Status.ToString(),
                    r.TotalPrice,
                    RoomNumber = r.Room.RoomNumber,
                    RoomDescription = r.Room.Description
                }).ToListAsync();

            return new ApiResponse { Data = data, StatusCode = 200 };
        }

        public async Task<ApiResponse> GetAllReservations()
        {
            var data = await _context.Reservations
                .Select(r => new {
                    r.Id,
                    r.GuestId,
                    GuestEmail = r.Guest.Email,
                    r.StartDate,
                    r.EndDate,
                    Status = r.Status.ToString(),
                    r.TotalPrice,
                    RoomNumber = r.Room.RoomNumber
                }).ToListAsync();

            return new ApiResponse { Data = data, StatusCode = 200 };
        }

        public async Task<ApiResponse> CancelMyReservation(int id, string userId)
        {
            var res = await _context.Reservations.FirstOrDefaultAsync(x => x.Id == id && x.GuestId == userId);
            if (res == null) return new ApiResponse { Errors = "Reservation not found for this user.", StatusCode = 404 };

            if (res.Status != ReservationStatus.Pending)
                return new ApiResponse { Errors = "Cancellation is only allowed for pending reservations.", StatusCode = 400 };

            res.Status = ReservationStatus.Cancelled;
            await _context.SaveChangesAsync();
            return new ApiResponse { Data = new { Message = "Reservation cancelled successfully", Id = id }, StatusCode = 200 };
        }
    }
}