namespace KwikBilla.Application.Common.Response
{
    public record ApiResponse<T>(
        bool Success, 
        string Message, 
        T? Data, 
        IDictionary<string, string[]>? Errors = null, 
        string? TraceId = null);

    public static class ApiResponse
    {
        public static ApiResponse<T> Ok<T>(T data, string message = "Successful") =>
            new(true, message, data);

        public static ApiResponse<object> Fail(string message, IDictionary<string, string[]>? errors = null, string? traceId = null) =>
            new(false, message, null, errors, traceId);
    }
}