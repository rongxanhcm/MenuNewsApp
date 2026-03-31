using MediatR;
using Microsoft.Extensions.Logging;

namespace MenuNewsApp.Application.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            // Ghi log trước khi chạy vào Handler
            _logger.LogInformation("[START] Hệ thống bắt đầu xử lý Request: {Name} - Dữ liệu: {@Request}", requestName, request);

            // Cho phép đi tiếp vào các Behavior khác hoặc vào thẳng Handler
            var response = await next();

            // Ghi log sau khi Handler đã xử lý xong
            _logger.LogInformation("[END] Hệ thống đã xử lý xong Request: {Name}", requestName);

            return response;
        }
    }
}