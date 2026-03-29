using MenuNewsApp.Application.Common.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace MenuNewsApp.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Lỗi hệ thống mặc định (HTTP 500)
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var result = JsonSerializer.Serialize(new { error = "Đã xảy ra lỗi hệ thống: " + exception.Message });

            // Xử lý lỗi không tìm thấy dữ liệu (HTTP 404)
            if (exception is NotFoundException notFoundException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                result = JsonSerializer.Serialize(new { error = notFoundException.Message });
            }
            // Xử lý lỗi xác thực dữ liệu đầu vào (HTTP 400)
            else if (exception is ValidationException validationException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new { errors = validationException.Errors.Select(e => e.ErrorMessage) });
            }

            await context.Response.WriteAsync(result);
        }
    }
}