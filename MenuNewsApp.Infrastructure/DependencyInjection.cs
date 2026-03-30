using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Infrastructure.Interceptors;
using MenuNewsApp.Infrastructure; // Nhớ Using cái AppDbContext của bạn
using MenuNewsApp.Infrastructure.Repositories; // Nhớ Using cái Repository của bạn
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MenuNewsApp.Infrastructure
{
    public static class DependencyInjection
    {
        // Thằng này cần thêm IConfiguration để nó tự đọc file appsettings.json lấy chuỗi kết nối
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Đăng ký Interceptor (Cái tự động điền ngày tháng lúc nãy)
            services.AddScoped<AuditableEntitySaveChangesInterceptor>();

            // 2. Khai báo Database
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                var interceptor = sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>();
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                       .AddInterceptors(interceptor);
            });

            // 3. Khai báo Repository (Tiêm Interface vào Class thực thi)
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IMenuRepository, MenuRepository>();
            services.AddScoped<INewsRepository, NewsRepository>();
            return services;
        }
    }
}