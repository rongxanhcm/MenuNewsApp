using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MenuNewsApp.Domain;
using MenuNewsApp.Application; // Import cái interface IAppDbContext để implement vào AppDbContext

namespace MenuNewsApp.Infrastructure
{
    // AppDbContext là lớp kế thừa từ DbContext của Entity Framework Core, nó sẽ đại diện cho Database Context của ứng dụng
    public class AppDbContext : DbContext, IAppDbContext
    {
        // Constructor này bắt buộc phải có để cấu hình kết nối DB sau này
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // Các DbSet đại diện cho các bảng trong Database, ở đây có 2 bảng: Menus và News
        public DbSet<Menu> Menus { get; set; }
        public DbSet<News> News { get; set; }
    }
}