using System.Net;
using System.Text.Json;
using UrbanBase.Application.Wrappers;
using UrbanBase.Core.Exceptions;

namespace UrbanBase.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next   = next;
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
                _logger.LogError(ex, "Excepción capturada en middleware: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = ex switch
            {
                UnauthorizedException => (int)HttpStatusCode.Unauthorized,
                NotFoundException     => (int)HttpStatusCode.NotFound,
                BusinessRuleException => (int)HttpStatusCode.Conflict,
                AppException          => (int)HttpStatusCode.BadRequest,
                _                     => (int)HttpStatusCode.InternalServerError
            };

            var message = ex is AppException
                ? ex.Message
                : "Ha ocurrido un error inesperado.";

            var response = ApiResponse<object>.Fail(message, new List<string> { ex.Message });
            var options  = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}