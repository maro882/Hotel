using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;

namespace Hotel_Managment_System.Services.Repo
{
    public interface IRoleServices
    {
        Task<ApiResponse> CreateRoleAsync(RoleDto dto);
        Task<ApiResponse> AssignRoleToUserAsync(UserRoleDto dto);
    }
}
