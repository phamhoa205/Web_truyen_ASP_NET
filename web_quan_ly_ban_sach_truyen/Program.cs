using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using web_quan_ly_ban_sach_truyen.Data;
namespace web_quan_ly_ban_sach_truyen
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<web_quan_ly_ban_sach_truyenContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("web_quan_ly_ban_sach_truyenContext") ?? throw new InvalidOperationException("Connection string 'web_quan_ly_ban_sach_truyenContext' not found.")));

            // add Identity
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
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession(); // kích hoạt phiên làm việc (lưu tạm vào giỏ hàng)
            app.UseAuthentication(); // kích hoạt xác thực
            app.UseAuthorization(); // phân quyền

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Tự động tạo quyền "Admin" và gán cho tài khoản admin@gmail.com
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                if (!roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
                {
                    roleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();
                }

                var adminUser = userManager.FindByEmailAsync("admin@gmail.com").GetAwaiter().GetResult();
                if (adminUser != null && !userManager.IsInRoleAsync(adminUser, "Admin").GetAwaiter().GetResult())
                {
                    userManager.AddToRoleAsync(adminUser, "Admin").GetAwaiter().GetResult();
                }
            }

            app.Run();
        }
    }
}
