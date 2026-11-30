using System.Net;
using System.Text.Json;

namespace FocusFlow.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = HttpStatusCode.InternalServerError;

            // Custom mapping (có thể mở rộng)
            if (ex.Message.Contains("not found"))
                statusCode = HttpStatusCode.NotFound;

            if (ex.Message.Contains("Invalid"))
                statusCode = HttpStatusCode.BadRequest;

            var response = new
            {
                success = false,
                message = ex.Message,
                statusCode = (int)statusCode
            };

            var json = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(json);
        }
    }
}
