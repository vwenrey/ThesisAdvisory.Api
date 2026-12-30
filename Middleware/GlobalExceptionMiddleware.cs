using System.Net;
using System.Text.Json;
using FluentValidation;

namespace ThesisAdvisory.Api.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            logger.LogWarning(ex, "Doğrulama hatası oluştu: {Path}", context.Request.Path);
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var payload = new
            {
                status = 400,
                error = "ValidationFailed",
                traceId = context.TraceIdentifier,
                errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogWarning(ex, "Kayıt bulunamadı: {Path}", context.Request.Path);
            await WriteErrorAsync(context, HttpStatusCode.NotFound, "NotFound", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogWarning(ex, "Yetkisiz erişim: {Path}", context.Request.Path);
            await WriteErrorAsync(context, HttpStatusCode.Forbidden, "Forbidden", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "İş kuralı ihlali: {Path}", context.Request.Path);
            await WriteErrorAsync(context, HttpStatusCode.BadRequest, "BusinessRuleViolation", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Beklenmeyen sunucu hatası: {Path}", context.Request.Path);
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "InternalServerError", "Beklenmeyen bir hata oluştu.");
        }
    }

    private static Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string error, string message)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var payload = new
        {
            status = (int)statusCode,
            error,
            message,
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}