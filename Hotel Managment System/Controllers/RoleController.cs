using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Services.Repo;
using Hotel_Managment_System.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Managment_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleServices _roleServices;

        public RolesController(IRoleServices roleServices)
        {
            _roleServices = roleServices;
        }

        [HttpPost("create-role")]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto dto)
        {
            var response = await _roleServices.CreateRoleAsync(dto);
            return HandleResponse(response);
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] UserRoleDto dto)
        {
            var response = await _roleServices.AssignRoleToUserAsync(dto);
            return HandleResponse(response);
        }

       


        
        private IActionResult HandleResponse(ApiResponse response)
        {
            if (response.StatusCode >= 200 && response.StatusCode < 300)
            {
                return ApiResponseHelper.Success(response.Data, response.StatusCode);
            }
            return ApiResponseHelper.Failure(response.Errors ?? response.Data, response.StatusCode);
        }
    }
}