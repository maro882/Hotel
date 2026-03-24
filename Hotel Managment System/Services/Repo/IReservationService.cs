using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;

public interface IReservationService
{
    // النزيل (User)
    Task<ApiResponse> CreateReservation(ReservationDto dto, string userId);
    Task<ApiResponse> GetMyReservations(string userId);
    Task<ApiResponse> CancelMyReservation(int id, string userId);

    // الموظف (Staff)
    Task<ApiResponse> GetAllReservations();
    Task<ApiResponse> UpdateReservationByStaff(int id, ReservationDto dto);
    Task<ApiResponse> ChangeStatusByStaff(int id, ReservationStatus status);
}