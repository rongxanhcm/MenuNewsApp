using FluentValidation;
using MediatR;

namespace MenuNewsApp.Application.Common.Behaviors
{
    // Đây là cái chốt chặn (Pipeline) của MediatR. Mọi request đều phải đi qua đây trước khi vào Handler.
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);
                var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
                var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

                // Nếu có lỗi, quăng thẳng vào mặt user, ngắt luồng ngay lập tức!
                if (failures.Count != 0)
                    throw new ValidationException(failures);
            }

            // Nếu an toàn, cho phép đi tiếp vào Handler
            return await next();
        }
    }
}