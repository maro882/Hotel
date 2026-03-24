using Hotel_Managment_System.Data;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;
using Hotel_Managment_System.Services.Repo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hotel_Managment_System.Services.Imp
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RoomService> _logger;

        public RoomService(AppDbContext context, ILogger<RoomService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse> GetAllRooms()
        {
            _logger.LogInformation("Fetching all rooms at Date: #{Date}", DateTime.UtcNow);

            var rooms = await _context.Rooms.ToListAsync();
            var result = rooms.Select(x => new
            {
                x.Id,
                x.RoomNumber,
                x.PricePerNight,
            });
            return new ApiResponse
            {
                Data = result,
                StatusCode = 200,
                Errors = null
            };
        }

        public async Task<ApiResponse> GetRoomById(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                _logger.LogWarning("Room with ID #{Id} not found at Date: #{Date}", id, DateTime.UtcNow);
                return new ApiResponse
                {
                    Data = null,
                    StatusCode = 404,
                    Errors = "Room not found"
                };
            }
            var result = new
            {
                room.RoomNumber,
                room.PricePerNight,
                room.Description,
            };

            return new ApiResponse
            {
                Data = result,
                StatusCode = 200,
                Errors = null
            };
        }

        public async Task<ApiResponse> CreateRoom(Room room)
        {
            _logger.LogInformation("Creating room #{RoomNumber} at Date: #{Date}", room.RoomNumber, DateTime.UtcNow);

            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();

            return new ApiResponse
            {
                Data = "Room created successfully",
                StatusCode = 201,
                Errors = null
            };
        }
    }
}