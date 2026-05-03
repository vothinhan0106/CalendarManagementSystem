using Microsoft.EntityFrameworkCore;
using CalendarManagementSystem.Data;
using CalendarManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. ĐĂNG KÝ CÁC DỊCH VỤ (DEPENDENCY INJECTION) ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddControllersWithViews();

// --- 2. XÂY DỰNG ỨNG DỤNG (BUILD) ---
var app = builder.Build();

// --- TỰ ĐỘNG CẬP NHẬT DATABASE & SEED DATA ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Tự động tạo DB nếu chưa có (Không xóa dữ liệu cũ)
        // context.Database.EnsureDeleted(); // Đã đóng dòng này để không bị mất dữ liệu khi restart app
        context.Database.EnsureCreated();

        Console.WriteLine(">>> Khởi động Database thành công!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi tự động cập nhật Database.");
    }
}

// --- 3. CẤU HÌNH PIPELINE XỬ LÝ HTTP (MIDDLEWARE) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calendar}/{action=Index}/{id?}");

app.Run();