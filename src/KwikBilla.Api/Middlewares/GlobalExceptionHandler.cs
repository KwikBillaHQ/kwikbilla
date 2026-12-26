using FluentValidation;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace KwikBilla.Api.Middlewares
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, 
            Exception exception, CancellationToken cancellationToken)
        {
            var (status, message) = exception switch
            {
                ValidationException e => (400, e.Errors.FirstOrDefault()?.ErrorMessage ?? "Validation failed"),
                UnauthorizedException e => (401, e.Message),
                ForbiddenException e => (403, e.Message),
                NotFoundException e => (404, e.Message),
                ConflictException e => (409, e.Message),
                DomainException e => (422, e.Message),
                ExternalServiceException e => (502, e.Message),
                BadHttpRequestException e => (e.StatusCode, "Invalid request"),
                _ => (500, "Something went wrong")
            };

            var level = status >= 500 ? LogLevel.Error : LogLevel.Warning;
            logger.Log(level, exception, "{Method} {Path} failed with {Status}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, status, httpContext.TraceIdentifier);

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(
                ApiResponse.Fail(message, traceId: httpContext.TraceIdentifier), cancellationToken);

            return true;
        }
    }
}