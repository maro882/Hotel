using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;

namespace Hotel_Managment_System.Services.Repo
{
    public interface IAuthServiecs
    {
        Task<AuthResponseDto> SignUp(SignUpDto dto);
        Task<AuthResponseDto> SignIn(SignInDto dto);
        Task<AuthResponseDto> CreateStaffAccount(SignUpDto dto);
    }
}
