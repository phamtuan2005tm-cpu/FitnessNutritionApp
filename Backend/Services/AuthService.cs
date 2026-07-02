using System;
using System.Threading.Tasks;
using Backend.Config;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        // Dùng Constructor để hệ thống tự nạp Database Config vào đây
        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. LOGIC XỬ LÝ ĐĂNG KÝ TÀI KHOẢN (ĐÃ CHẠY NGON)
        // ==========================================
        public async Task<string> RegisterAsync(string email, string password, string role)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Email == email);
            if (userExists)
            {
                return "Email đã tồn tại trên hệ thống!";
            }

            // Sử dụng thư viện BCrypt để băm bảo mật mật khẩu
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Email = email,
                PasswordHashed = passwordHash,
                Role = string.IsNullOrEmpty(role) ? "User" : role,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return "Đăng ký tài khoản thành công!";
        }

        // ==========================================
        // 2. LOGIC XỬ LÝ ĐĂNG NHẬP TÀI KHOẢN (MẢNH GHÉP CÒN THIẾU)
        // ==========================================
        public async Task<string> LoginAsync(string email, string password)
        {
            // Tìm xem Email này có tồn tại trong Docker MySQL không
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return "Email hoặc mật khẩu không chính xác!";
            }

            // Sử dụng BCrypt để đối chiếu mật khẩu thô gửi lên với mật khẩu băm dưới DB
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHashed);
            if (!isPasswordValid)
            {
                return "Email hoặc mật khẩu không chính xác!";
            }

            // Tạm thời trả về thông báo thành công (Sprint sau sẽ đổi chỗ này thành sinh mã JWT Token)
            return "Đăng nhập thành công!";
        }
    }
}