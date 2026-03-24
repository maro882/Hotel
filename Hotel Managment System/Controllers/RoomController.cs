using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;
using Hotel_Managment_System.Services.Repo;
using Hotel_Managment_System.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Managment_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [Authorize(Roles = "Staff,Guest")]
        [HttpGet("GetAllRooms")]
        public async Task<IActionResult> GetAllRooms()
        {
            var result = await _roomService.GetAllRooms();

            if (result.StatusCode >= 400)
            {
                return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
            }

            return ApiResponseHelper.Success(result.Data, result.StatusCode);
        }

        [Authorize(Roles = "Staff,Guest")]
        [HttpGet("GetRoomById/{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var result = await _roomService.GetRoomById(id);

            if (result.StatusCode >= 400)
            {
                return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
            }

            return ApiResponseHelper.Success(result.Data, result.StatusCode);
        }

        [Authorize(Roles = "Staff")]
        [HttpPost("CreateRoom")]
        public async Task<IActionResult> CreateRoom([FromBody] RoomDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ApiResponseHelper.Failure(ModelState, 400);
            }
            var room = new Room
            {
                Description = dto.Description,
                PricePerNight = dto.PricePerNight,
                RoomNumber = dto.RoomNumber,
            };
            var result = await _roomService.CreateRoom(room);

            if (result.StatusCode >= 400)
            {
                return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
            }

            return ApiResponseHelper.Success(result.Data, result.StatusCode);
        }
    }
}