using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;
using Hotel_Managment_System.Services.Repo;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Managment_System.Services.Imp
{
    public class RoleServices : IRoleServices
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleServices(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<ApiResponse> CreateRoleAsync(RoleDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return new ApiResponse { Data = "Role name cannot be empty.", StatusCode = 400 };

            if (await _roleManager.RoleExistsAsync(dto.RoleName))
                return new ApiResponse { Data = "Role already exists.", StatusCode = 400 };

            var result = await _roleManager.CreateAsync(new IdentityRole(dto.RoleName));

            if (result.Succeeded)
                return new ApiResponse { Data = $"Role '{dto.RoleName}' created.", StatusCode = 201 };

            return new ApiResponse { Errors = result.Errors.Select(e => e.Description), StatusCode = 400 };
        }

        public async Task<ApiResponse> AssignRoleToUserAsync(UserRoleDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return new ApiResponse { Data = "User not found.", StatusCode = 404 };

            if (!await _roleManager.RoleExistsAsync(dto.RoleName))
                return new ApiResponse { Data = "Role does not exist.", StatusCode = 404 };

            var result = await _userManager.AddToRoleAsync(user, dto.RoleName);

            if (result.Succeeded)
                return new ApiResponse { Data = $"Role '{dto.RoleName}' assigned to {dto.Email}.", StatusCode = 200 };

            return new ApiResponse { Data = "User already has this role or assignment failed.", StatusCode = 400 };
        }

        public async Task<ApiResponse> RemoveRoleFromUserAsync(UserRoleDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return new ApiResponse { Data = "User not found.", StatusCode = 404 };

            var result = await _userManager.RemoveFromRoleAsync(user, dto.RoleName);

            if (result.Succeeded)
                return new ApiResponse { Data = $"Role '{dto.RoleName}' removed from {dto.Email}.", StatusCode = 200 };

            return new ApiResponse { Data = "Failed to remove role.", StatusCode = 400 };
        }

        public async Task<ApiResponse> GetAllRolesAsync()
        {
            var roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            return new ApiResponse { Data = roles, StatusCode = 200 };
        }
    }
}