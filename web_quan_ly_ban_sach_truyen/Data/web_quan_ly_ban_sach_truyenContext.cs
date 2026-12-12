using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using web_quan_ly_ban_sach_truyen.Models;

namespace web_quan_ly_ban_sach_truyen.Data
{
    public class web_quan_ly_ban_sach_truyenContext : IdentityDbContext
    {
        public web_quan_ly_ban_sach_truyenContext (DbContextOptions<web_quan_ly_ban_sach_truyenContext> options)
            : base(options)
        {
        }

        public DbSet<web_quan_ly_ban_sach_truyen.Models.Category> Category { get; set; } = default!;
        public DbSet<web_quan_ly_ban_sach_truyen.Models.Book> Book { get; set; } = default!;
        public DbSet<web_quan_ly_ban_sach_truyen.Models.Order> Order { get; set; } = default!;
        public DbSet<web_quan_ly_ban_sach_truyen.Models.OrderDetail> OrderDetail { get; set; } = default!;
    }
}
