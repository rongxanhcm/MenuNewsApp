using FluentValidation;
using MediatR;
using MenuNewsApp.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MenuNewsApp.Application
{
    // Class phải là static (tĩnh) để viết Extension Method
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly(); // Tự động tìm cái project hiện tại

            // 1. Khai báo AutoMapper
            services.AddAutoMapper(assembly);

            // 2. Khai báo FluentValidation
            services.AddValidatorsFromAssembly(assembly);

            // 3. Khai báo MediatR và nhét Behavior vào Pipeline
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);

                // Thứ tự 
                // 1. Ghi log đầu tiên
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

                // 2. Bắt đầu bấm giờ
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));

                // 3. Kiểm tra dữ liệu (Validation)
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

            return services;
        }
    }
}