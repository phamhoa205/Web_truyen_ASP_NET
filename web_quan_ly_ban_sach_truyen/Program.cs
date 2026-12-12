using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using web_quan_ly_ban_sach_truyen.Data;
using web_quan_ly_ban_sach_truyen.Models;

namespace web_quan_ly_ban_sach_truyen
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Chuyển sang dùng SQLite lưu thành file bookstore.db
            builder.Services.AddDbContext<web_quan_ly_ban_sach_truyenContext>(options =>
                options.UseSqlite("Data Source=bookstore.db"));

            // Add Identity
            builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<web_quan_ly_ban_sach_truyenContext>()
                .AddDefaultTokenProviders();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession(); // thêm dịch vụ lưu vào giỏ hàng

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession(); // kích hoạt phiên làm việc (lưu tạm vào giỏ hàng)
            app.UseAuthentication(); // kích hoạt xác thực
            app.UseAuthorization(); // phân quyền

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Tự động tạo bảng SQLite, tài khoản Admin và nạp dữ liệu từ seed-data.sql
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                SeedData.InitializeAsync(services).GetAwaiter().GetResult();
            }

            app.Run();
        }
    }
}