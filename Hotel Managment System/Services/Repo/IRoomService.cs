using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;

namespace Hotel_Managment_System.Services.Repo
{
    public interface IRoomService
    {
        Task<ApiResponse> GetAllRooms();
        Task<ApiResponse> GetRoomById(int id);
        Task<ApiResponse> CreateRoom(Room room);
    }
}