using Backend.Config; // Kích hoạt thư mục Config của chúng ta
using Backend.Services;
using Microsoft.EntityFrameworkCore; // Kích hoạt thư viện EF Core

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. CẤU HÌNH CÁC DỊCH VỤ (SERVICES CONTAINER)
// =========================================================================

// Lấy chuỗi kết nối từ file appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Đăng ký AppDbContext sử dụng MySQL (Pomelo) vào hệ thống
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 30)) // Ép hệ thống nhận diện luôn bản MySQL 8.0 trong Docker
    )
);
// Đăng ký dịch vụ AuthService vào hệ thống IoC Container
builder.Services.AddScoped<AuthService>();
// Thêm các dịch vụ Controller để xử lý API sau này
builder.Services.AddControllers();

// Giữ lại cấu hình Swagger/OpenAPI để test giao diện API
builder.Services.AddOpenApi();

var app = builder.Build();

// =========================================================================
// 2. CẤU HÌNH LUỒNG XỬ LÝ (HTTP REQUEST PIPELINE / MIDDLEWARE)
// =========================================================================

// Nếu là môi trường Code thử nghiệm (Development) thì bật trang tài liệu API
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Tự động chuyển hướng sang giao diện bảo mật HTTPS
app.UseHttpsRedirection();

// Kích hoạt tính năng phân quyền hệ thống
app.UseAuthorization();

// Điều hướng các Request chạy vào các file Controller của chúng ta
app.MapControllers();

// Khởi chạy Server Backend
app.Run();