using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MenuNewsApp.Infrastructure
{
    // Class này implement IDesignTimeDbContextFactory
    // Chức năng: Chỉ để phục vụ cho việc gõ lệnh Migration của EF Core
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Ép cứng chuỗi kết nối vào đây để tool EF Core không phải đi tìm ở đâu xa
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=MenuNewsDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
