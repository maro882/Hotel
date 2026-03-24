using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotel_Managment_System.Dtos.req;
using Hotel_Managment_System.Dtos.res;
using Hotel_Managment_System.Models;
using Hotel_Managment_System.Services.Repo;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Workspace.Application.Services
{
    public class AuthServices : IAuthServiecs
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AuthServices> _logger;
        private readonly IJwtService _jwtService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthServices(UserManager<ApplicationUser> userManager, ILogger<AuthServices> logger, IJwtService jwtService, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _logger = logger;
            _jwtService = jwtService;
            _signInManager = signInManager;
        }

        public async Task<bool> CheckUserExists(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user != null)
            {
                _logger.LogWarning("SignUp failed: Email {Email} already exists at Date : #{Date}", Email, DateTime.UtcNow);
                return false;
            }
            return true;
        }

        public async Task<IdentityResult> CreateUser(ApplicationUser User, string Password)
        {
            var result = await _userManager.CreateAsync(User, Password);
            if (!result.Succeeded)
            {
                var errorMessages = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("SignUp failed for email #{Email}. Errors: #{Errors} at Date: #{Date}", User.Email, errorMessages, DateTime.UtcNow);
            }
            return result;
        }

        public async Task<AuthResponseDto> SignIn(SignInDto dto)
        {
            _logger.LogInformation("SignIn attempt for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                _logger.LogWarning("User is not exists with this email : #{Email}", dto.Email);
                return new AuthResponseDto()
                {
                    IsSuccess = false,
                    Message = "User is not exists with this email"
                };
            }

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: false, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                _logger.LogCritical("User account #{Email} is locked out at Date: #{Date}", dto.Email, DateTime.UtcNow);
                return new AuthResponseDto() { IsSuccess = false, Message = "Account is locked" };
            }

            if (!result.Succeeded)
            {
                _logger.LogWarning("SignIn failed for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);
                return new AuthResponseDto()
                {
                    IsSuccess = false,
                    Message = "Sign In failed"
                };
            }

            var token = await _jwtService.GenerateToken(user);
            return new AuthResponseDto()
            {
                Data = token,
                IsSuccess = true,
                Message = "SignIn Succesfully"
            };
        }

        public async Task<AuthResponseDto> SignUp(SignUpDto dto)
        {
            _logger.LogInformation("SignUp attempt for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);

            var checkUserExists = await CheckUserExists(dto.Email);
            if (checkUserExists == false)
            {
                return new AuthResponseDto()
                {
                    IsSuccess = false,
                    Message = "User with this email already exists"
                };
            }

            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName,
            };

            var result = await CreateUser(user, dto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDto()
                {
                    IsSuccess = false,
                    Errors = result.Errors.Select(e => e.Description)
                };
            }

            await _userManager.AddToRoleAsync(user, "Guest");
            _logger.LogInformation("SignUp successful for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);

            return new AuthResponseDto
            {
                Message = "Account created successfully.",
                IsSuccess = true
            };
        }
        public async Task<AuthResponseDto> CreateStaffAccount(SignUpDto dto)
        {
            _logger.LogInformation("Staff creation attempt for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);

            var checkUserExists = await _userManager.FindByEmailAsync(dto.Email);
            if (checkUserExists != null)
            {
                _logger.LogWarning("Staff creation failed: Email #{Email} already exists at Date: #{Date}", dto.Email, DateTime.UtcNow);
                return new AuthResponseDto { IsSuccess = false, Message = "Email already exists" };
            }

            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Errors = result.Errors.Select(e => e.Description)
                };
            }

            
            await _userManager.AddToRoleAsync(user, "Staff");

            _logger.LogInformation("Staff account created successfully for email: #{Email} at Date: #{Date}", dto.Email, DateTime.UtcNow);

            return new AuthResponseDto { IsSuccess = true, Message = "Staff account created successfully." };
        }
    }
}