using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Models;
using Hotel_Managment_System.Services.Repo;
using Hotel_Managment_System.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotel_Managment_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }


        [HttpPost("Book")]
        public async Task<IActionResult> CreateReservation([FromBody] ReservationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _reservationService.CreateReservation(dto, userId);

            if (result.StatusCode == 201)
                return ApiResponseHelper.Success(result.Data, result.StatusCode);

            return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
        }

        [HttpGet("MyReservations")]
        public async Task<IActionResult> GetMyReservations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _reservationService.GetMyReservations(userId);
            return ApiResponseHelper.Success(result.Data, result.StatusCode);
        }

        [HttpPatch("Cancel/{id}")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _reservationService.CancelMyReservation(id, userId);

            if (result.StatusCode == 200)
                return ApiResponseHelper.Success(result.Data, result.StatusCode);

            return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
        }


        [HttpGet("All")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _reservationService.GetAllReservations();
            return ApiResponseHelper.Success(result.Data, result.StatusCode);
        }

        [HttpPut("UpdateByStaff/{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateReservation(int id, [FromBody] ReservationDto dto)
        {
            var result = await _reservationService.UpdateReservationByStaff(id, dto);

            if (result.StatusCode == 200)
                return ApiResponseHelper.Success(result.Data, result.StatusCode);

            return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
        }

        [HttpPatch("ChangeStatus/{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> ChangeStatus(int id, [FromQuery] ReservationStatus status)
        {
            var result = await _reservationService.ChangeStatusByStaff(id, status);

            if (result.StatusCode == 200)
                return ApiResponseHelper.Success(result.Data, result.StatusCode);

            return ApiResponseHelper.Failure(result.Errors, result.StatusCode);
        }
    }
}