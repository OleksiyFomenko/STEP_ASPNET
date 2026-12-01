using System.Text.Json;

namespace ClientManagementAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exeption for request {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path
                    );
                if(context.Response.HasStarted)
                {
                    throw;
                }
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                context.Response.ContentType = "application/json";

                var responce = new
                {
                    statusCode = 500,
                    message = "An unexpected error occurred"
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(responce));
            }
        }
    }
}
