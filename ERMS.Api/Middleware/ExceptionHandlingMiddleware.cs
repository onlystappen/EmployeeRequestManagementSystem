using System.Net;
using System.Text.Json;
using ERMS.Application.Common.Exceptions;
using ERMS.Application.DTOs.Common;

namespace ERMS.Api.Middleware
{
    /// <summary>
    /// Uygulama genelinde fırlatılan istisnaları yakalayıp Bölüm 5.6'daki standart hata modeline
    /// ({code, message, errors}) dönüştüren global exception handling middleware'i.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, error) = exception switch
            {
                NotFoundException => (HttpStatusCode.NotFound, new ApiErrorDto { Code = "NOT_FOUND", Message = exception.Message }),
                ForbiddenAccessException => (HttpStatusCode.Forbidden, new ApiErrorDto { Code = "FORBIDDEN", Message = exception.Message }),
                AuthenticationFailedException => (HttpStatusCode.Unauthorized, new ApiErrorDto { Code = "INVALID_CREDENTIALS", Message = exception.Message }),
                ValidationAppException vex => (HttpStatusCode.BadRequest, new ApiErrorDto { Code = "VALIDATION_ERROR", Message = "Doğrulama hatası.", Errors = vex.Errors.Count > 0 ? vex.Errors : null }),
                BusinessRuleException => (HttpStatusCode.BadRequest, new ApiErrorDto { Code = "BUSINESS_RULE_VIOLATION", Message = exception.Message }),
                _ => (HttpStatusCode.InternalServerError, new ApiErrorDto { Code = "INTERNAL_ERROR", Message = "Beklenmeyen bir hata oluştu." })
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(exception, "Beklenmeyen hata: {Message}", exception.Message);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(error, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await context.Response.WriteAsync(json);
        }
    }
}
