using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ClientManagementAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Requet started: {Method} {Path}",
                context.Request.Method,
                context.Request.Path                
                );
            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                var elapsed = stopwatch.ElapsedMilliseconds;

                if (elapsed > 1000) 
                {
                    _logger.LogWarning("Slow request: {Method} {Path}. Execution time: {Elapsed} ms",
                        context.Request.Method,
                        context.Request.Path,
                        elapsed
                        );
                }
                else
                {
                    _logger.LogInformation(
                    "Request finished: {Method} {Path}  completed in {ElapsedMilliseconds} ms | Status: {StatusCode}",
                    context.Request.Method,
                    context.Request.Path,
                    elapsed,
                    context.Response.StatusCode
                    );
                }
                
            }
        }
    }
}
