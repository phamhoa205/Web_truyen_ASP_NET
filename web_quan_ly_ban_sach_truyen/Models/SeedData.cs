using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using web_quan_ly_ban_sach_truyen.Data;

namespace web_quan_ly_ban_sach_truyen.Models
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<web_quan_ly_ban_sach_truyenContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // 1. Tự động tạo toàn bộ bảng trong SQLite
            await context.Database.EnsureCreatedAsync();

            // 2. Tạo quyền Admin và tài khoản admin@gmail.com
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 2.1. Tạo tài khoản người dùng thường user@gmail.com
            var normalEmail = "user@gmail.com";
            var normalUser = await userManager.FindByEmailAsync(normalEmail);
            if (normalUser == null)
            {
                normalUser = new IdentityUser
                {
                    UserName = normalEmail,
                    Email = normalEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(normalUser, "User@123");
            }

            // 3. Đọc file seed-data.sql và nạp 50 thể loại + 100 sách vào SQLite nếu bảng đang trống
            if (!await context.Category.AnyAsync())
            {
                var sqlPath = Path.Combine(AppContext.BaseDirectory, "seed-data.sql");
                if (File.Exists(sqlPath))
                {
                    var sql = await File.ReadAllTextAsync(sqlPath);

                    // Chuyển đổi cú pháp T-SQL sang SQLite:
                    // - Bỏ tiền tố N'...' thành '...'
                    sql = Regex.Replace(sql, @"\bN'", "'");
                    // - Xóa các lệnh riêng của SQL Server (nếu có trong phần sách bên dưới)
                    sql = Regex.Replace(sql, @"SET\s+IDENTITY_INSERT\s+[^\r\n]+", "", RegexOptions.IgnoreCase);
                    sql = Regex.Replace(sql, @"^\s*GO\s*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                    await context.Database.ExecuteSqlRawAsync(sql);
                }
            }
        }
    }
}