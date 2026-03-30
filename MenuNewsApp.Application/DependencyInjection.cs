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

            // 3. Khai báo MediatR và nhét ValidationBehavior vào Pipeline
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

            return services;
        }
    }
}