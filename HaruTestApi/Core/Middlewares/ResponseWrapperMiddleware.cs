using HaruTestApi.Core.Exceptions;
using System.Net;
using System.Text;
using System.Text.Json;

namespace HaruTestApi.Core.Middlewares
{
    public class ResponseWrapperMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseWrapperMiddleware> _logger;

        public ResponseWrapperMiddleware(RequestDelegate next, ILogger<ResponseWrapperMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            if (path.Contains("swagger") || path.Contains("favicon") || path.Contains("index.html"))
            {
                await _next(context);
                return;
            }

            var originalBodyStream = context.Response.Body;
            using var newBodyStream = new MemoryStream();
            context.Response.Body = newBodyStream;

            try
            {
                await _next(context);
                await HandleSuccessAsync(context, newBodyStream, originalBodyStream);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, originalBodyStream);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }

        private static async Task HandleSuccessAsync(HttpContext context, MemoryStream newBodyStream, Stream originalBodyStream)
        {
            newBodyStream.Seek(0, SeekOrigin.Begin);
            var bodyText = await new StreamReader(newBodyStream).ReadToEndAsync();
            newBodyStream.Seek(0, SeekOrigin.Begin);

            object? parsedBody = null;
            try
            {
                parsedBody = string.IsNullOrWhiteSpace(bodyText)
                    ? null
                    : JsonSerializer.Deserialize<object>(bodyText);
            }
            catch
            {
                parsedBody = bodyText;
            }

            var statusCode = context.Response.StatusCode == 0 ? 200 : context.Response.StatusCode;

            var response = new
            {
                message = "Operación exitosa",
                data = parsedBody,
                success = true,
                status = statusCode
            };

            var json = JsonSerializer.Serialize(response);
            var bytes = Encoding.UTF8.GetBytes(json);

            context.Response.ContentType = "application/json";
            context.Response.ContentLength = bytes.Length;
            context.Response.StatusCode = statusCode;

            await originalBodyStream.WriteAsync(bytes, 0, bytes.Length);
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex, Stream originalBodyStream)
        {
            var response = context.Response;

            response.Clear();
            response.Body = originalBodyStream;
            response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = ex.Message;

            if (ex is BaseException baseEx)
            {
                statusCode = (int)baseEx.StatusCode;
                message = baseEx.Message;
            }
            else
            {
                statusCode = ex switch
                {
                    ArgumentException => (int)HttpStatusCode.BadRequest,
                    KeyNotFoundException => (int)HttpStatusCode.NotFound,
                    UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                    InvalidOperationException => (int)HttpStatusCode.Conflict,
                    _ => (int)HttpStatusCode.InternalServerError
                };
            }

            response.StatusCode = statusCode;

            var errorResponse = new
            {
                message,
                status = statusCode,
                success = false
            };

            await response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
    }
}
