using System.Threading.Tasks;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Đường dẫn API: api/auth
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // ==========================================
        // ENDPOINT 1: ĐĂNG KÝ (ĐÃ CHẠY NGON)
        // ==========================================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Dữ liệu đầu vào không hợp lệ!" });
            }

            var result = await _authService.RegisterAsync(request.Email, request.Password, request.Role);

            if (result == "Email đã tồn tại trên hệ thống!")
            {
                return Conflict(new { message = result });
            }

            return Ok(new { message = result });
        }

        // ==========================================
        // ENDPOINT 2: CHÈN ĐĂNG NHẬP VÀO ĐÂY!
        // ==========================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { message = "Dữ liệu đầu vào không hợp lệ!" });
            }

            // Gọi xuống tầng Service để kiểm tra tài khoản, mật khẩu băm
            var result = await _authService.LoginAsync(request.Email, request.Password);

            if (result == "Email hoặc mật khẩu không chính xác!")
            {
                return Unauthorized(new { message = result });
            }

            return Ok(new { message = result });
        }

    } // Hết class AuthController

    // ==========================================
    // CÁC ĐỐI TƯỢNG TRUNG GIAN (DTOs)
    // ==========================================
    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
} // Hết namespace