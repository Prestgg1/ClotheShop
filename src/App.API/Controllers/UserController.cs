using App.BL.DTOs;
using App.BL.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        // ✅ REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                await _service.RegisterAsync(dto);

                return Ok(new
                {
                    message = "User registered successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }

        // ✅ LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                string userAgent = Request.Headers["User-Agent"].ToString();
                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                var session = await _service.LoginAsync(dto, userAgent, ipAddress);

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,    // JavaScript tərəfindən oxuna bilməz (Təhlükəsizlik üçün)
                    Secure = true,      // Yalnız HTTPS üzərindən göndərilir
                    SameSite = SameSiteMode.None, // CSRF hücumlarından qorunmaq üçün
                    Expires = session.ExpiresAt
                };

                Response.Cookies.Append("SessionId", session.Id.ToString(), cookieOptions);

                return Ok(new { message = "Giriş uğurludur" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // ✅ UPDATE
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateProfileDto dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);

                return Ok(new
                {
                    message = "User updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
        // ✅ DELETE
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAsync(id);

                return Ok(new
                {
                    message = "User deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
    }
}

