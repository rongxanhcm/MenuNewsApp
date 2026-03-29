using FluentValidation;
using MediatR;
using MenuNewsApp.Application.Common.Interfaces;
using MenuNewsApp.Application.UseCases.Menus;
using MenuNewsApp.Infrastructure;
using MenuNewsApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Đăng ký AutoMapper quét toàn bộ tầng Application
builder.Services.AddAutoMapper(typeof(MenuNewsApp.Application.UseCases.Menus.Commands.CreateMenuCommand).Assembly);
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddValidatorsFromAssembly(typeof(MenuNewsApp.Application.UseCases.Menus.Commands.CreateMenuCommand).Assembly);

// 2. Đăng ký MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(MenuNewsApp.Application.UseCases.Menus.Commands.CreateMenuCommand).Assembly);

    // Thêm dòng này: Khởi động Trạm kiểm soát FluentValidation
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(MenuNewsApp.Application.Common.Behaviors.ValidationBehavior<,>));
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Kích hoạt Static Files (HTML, CSS, JS)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
