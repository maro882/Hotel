using Hotel_Managment_System.Models;

namespace Hotel_Managment_System.Services.Repo
{
    public interface IJwtService
    {
        Task<string> GenerateToken(ApplicationUser user);
    }
}
