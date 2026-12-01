using Linkra.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace Linkra.Api.Extensions;

public static class ApiResponseExtensions
{
    public static IMvcBuilder AddApiResponseForInvalidModel(this IMvcBuilder builder)
    {
        return builder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var isBodyError = context.ModelState.Keys.Any(k => k == "" || k == "$" || k.StartsWith("$."));

                var message = isBodyError
                    ? "İstek gövdesi okunamadı. Geçerli bir JSON gönderdiğinizden emin olun."
                    : string.Join(" ", context.ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));

                return new BadRequestObjectResult(new ApiResponse(message));
            };
        });
    }

    public static IApplicationBuilder UseApiResponseForStatusCodes(this IApplicationBuilder app)
    {
        return app.UseStatusCodePages(async context =>
        {
            var response = context.HttpContext.Response;

            var message = response.StatusCode switch
            {
                StatusCodes.Status401Unauthorized => "Bu işlem için giriş yapmanız gerekiyor.",
                StatusCodes.Status403Forbidden => "Bu işlem için yetkiniz yok.",
                StatusCodes.Status404NotFound => "İstenen adres bulunamadı.",
                StatusCodes.Status405MethodNotAllowed => "Bu adres bu HTTP metodunu desteklemiyor.",
                _ => "İstek işlenemedi."
            };

            await response.WriteAsJsonAsync(new ApiResponse(message));
        });
    }
}