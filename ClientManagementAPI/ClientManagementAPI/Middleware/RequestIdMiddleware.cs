namespace ClientManagementAPI.Middleware
{
    public class RequestIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestIdMiddleware> _logger;

        public RequestIdMiddleware(RequestDelegate next, ILogger<RequestIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestId = Guid.NewGuid().ToString();

            context.Items["RequestId"] = requestId;

            context.Response.Headers["X-Request-ID"] = requestId;

            _logger.LogInformation(
                "Request started. RequestId: {RequestId}",
                requestId);

            await _next(context);

            _logger.LogInformation(
                "Request finished. RequestId: {RequestId}",
                requestId);
        }
    }
}
