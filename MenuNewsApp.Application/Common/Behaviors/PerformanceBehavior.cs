using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MenuNewsApp.Application.Common.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly Stopwatch _timer;
        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;

        public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
        {
            _timer = new Stopwatch();
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            _timer.Start();

            var response = await next();

            _timer.Stop();

            var elapsedMilliseconds = _timer.ElapsedMilliseconds;

            // Nếu thời gian chạy vượt quá 500ms (nửa giây), ghi log cảnh báo Warning
            if (elapsedMilliseconds > 500)
            {
                var requestName = typeof(TRequest).Name;

                _logger.LogWarning("[PERFORMANCE WARNING] Request {Name} chạy quá chậm ({ElapsedMilliseconds} mili-giây). Dữ liệu: {@Request}",
                    requestName, elapsedMilliseconds, request);
            }

            return response;
        }
    }
}