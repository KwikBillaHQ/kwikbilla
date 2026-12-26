using KwikBilla.Application.Abstractions;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace KwikBilla.Application.Common.Decorators
{
    public class LoggingDecorator<TRequest, TResponse>(IHandler<TRequest, TResponse> inner, ILogger<LoggingDecorator<TRequest, TResponse>> logger) : IHandler<TRequest, TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, CancellationToken ct)
        {
            var name = typeof(TRequest).Name;
            var start = Stopwatch.GetTimestamp();
            logger.LogInformation("Handling {Request}", name);

            var response = await inner.Handle(request, ct);

            logger.LogInformation("Handled {Request} in {Elapsed} ms",
                name, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            return response;
        }
    }
}