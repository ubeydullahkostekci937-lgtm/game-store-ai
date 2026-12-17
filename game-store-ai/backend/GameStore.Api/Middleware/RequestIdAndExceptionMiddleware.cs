using System;
using System.Threading.Tasks;
using GameStore.Application.DTOs;
using GameStore.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GameStore.Api.Middleware;

/// <summary>
/// Bölüm 04 (Hata Yönetimi, Loglama ve İzleme):
/// - Her isteğe x-request-id ekler.
/// - 4xx beklenen alan hatalarını WARN, 5xx beklenmeyen hataları ERROR seviyesinde loglar.
/// - Üretimde istemciye asla stack trace sızdırmaz.
/// </summary>
public sealed class RequestIdAndExceptionMiddleware
{
    private const string RequestIdHeader = "x-request-id";
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestIdAndExceptionMiddleware> _logger;

    public RequestIdAndExceptionMiddleware(
        RequestDelegate next,
        ILogger<RequestIdAndExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = context.Request.Headers[RequestIdHeader].ToString();
        if (string.IsNullOrWhiteSpace(requestId))
            requestId = Guid.NewGuid().ToString("N");

        context.Items[RequestIdHeader] = requestId;
        context.Response.Headers[RequestIdHeader] = requestId;

        using (_logger.BeginScope("RequestId:{RequestId}", requestId))
        {
            try
            {
                await _next(context);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(
                    "Beklenen iş/doğrulama hatası ({Kind} - {StatusCode}): {Message} | Path={Path}",
                    ex.ErrorKind, ex.StatusCode, ex.Message, context.Request.Path);

                context.Response.StatusCode = ex.StatusCode;
                await context.Response.WriteAsJsonAsync(
                    new ApiErrorResponse(new ApiErrorDetail(ex.ErrorKind, ex.Message), requestId));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Beklenmeyen sistem hatası oluştu | Path={Path} | RequestId={RequestId}",
                    context.Request.Path, requestId);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    new ApiErrorResponse(
                        new ApiErrorDetail("internal_error", "Beklenmeyen bir sunucu hatası oluştu. Lütfen x-request-id ile destek ekibine başvurun."),
                        requestId));
            }
        }
    }
}
