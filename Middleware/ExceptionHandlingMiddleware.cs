using StudentManagementAPI.Exceptions;
using System.Net;
using System.Text.Json;

namespace StudentManagementAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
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

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            var result = string.Empty;

            if (exception is NotFoundException)
            {
                code = HttpStatusCode.NotFound;
                result = JsonSerializer.Serialize(new { error = exception.Message });
            }
            else if (exception is System.Exception && exception.Message.Contains("already exists"))
            {
                code = HttpStatusCode.Conflict;
                result = JsonSerializer.Serialize(new { error = exception.Message });
            }
            else
            {
                var env = context.RequestServices.GetService<IWebHostEnvironment>();
                if (env?.IsDevelopment() == true)
                {
                    result = JsonSerializer.Serialize(new
                    {
                        error = exception.Message,
                        stackTrace = exception.StackTrace
                    });
                }
                else
                {
                    result = JsonSerializer.Serialize(new
                    {
                        error = "An error occurred while processing your request."
                    });
                }
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            return context.Response.WriteAsync(result);
        }
    }
}
