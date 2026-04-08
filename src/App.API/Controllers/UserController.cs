using App.BL.DTOs;
using App.BL.Services.Abstracts;
using App.BL.Services.Concretes;
using App.Core.Entities.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // ================= REGISTER =================
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                await _userService.RegisterAsync(dto);

                return Ok(new
                {
                    message = "User registered successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // ================= LOGIN =================
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                var user = await _userService.LoginAsync(dto);

                return Ok(new
                {
                    message = "Login successful",
                    data = new
                    {
                        user.Id,
                        user.Username,
                        user.Email
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // ================= UPDATE PROFILE =================
        [HttpPut("update-profile/{userId}")]
        public async Task<IActionResult> UpdateProfile(Guid userId, UpdateProfileDto dto)
        {
            try
            {
                await _userService.UpdateProfileAsync(userId, dto);

                return Ok(new
                {
                    message = "Profile updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
} 

