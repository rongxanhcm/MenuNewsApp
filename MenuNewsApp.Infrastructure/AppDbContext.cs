using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Infrastructure
{
    public class AppDbContext : DbContext
    {
        // Constructor này bắt buộc phải có để cấu hình kết nối DB sau này
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Khai báo 2 cái kho chứa dữ liệu (giống như _context.LinhThus của bạn ngày xưa)
        public DbSet<Menu> Menus { get; set; }
        public DbSet<News> News { get; set; }
    }
}