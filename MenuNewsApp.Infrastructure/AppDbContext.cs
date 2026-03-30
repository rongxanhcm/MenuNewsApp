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
    public class AppDbContext : DbContext
    {
        // Constructor này bắt buộc phải có để cấu hình kết nối DB sau này
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // Các DbSet đại diện cho các bảng trong Database, ở đây có 2 bảng: Menus và News
        public DbSet<Menu> Menus { get; set; }
        public DbSet<News> News { get; set; }

        // Ghi đè hàm OnModelCreating để tự tay cấu hình liên kết (Fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CHỨNG MINH LIÊN KẾT 1-N GIỮA MENU VÀ NEWS TẠI ĐÂY:
            modelBuilder.Entity<News>(entity =>
            {
                // 1. Một bài News thì phải thuộc về một Menu (HasOne)
                entity.HasOne(n => n.Menu)
                      // 2. Một Menu có thể có nhiều bài News (WithMany)
                      .WithMany(m => m.News)
                      // 3. Khóa ngoại liên kết chính là cột MenuId (HasForeignKey)
                      .HasForeignKey(n => n.MenuId)
                      // 4. (Tùy chọn) Xóa Menu thì xóa luôn News con
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Tiện tay cấu hình thêm cho bảng Menu cho lão lé mắt:
            modelBuilder.Entity<Menu>(entity =>
            {
                // Tên Menu bắt buộc phải có, tối đa 200 ký tự
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
            });
        }
    }
}