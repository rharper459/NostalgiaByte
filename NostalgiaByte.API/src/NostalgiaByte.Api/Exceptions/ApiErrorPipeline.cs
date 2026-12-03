using Microsoft.AspNetCore.Antiforgery;

namespace NostalgiaByte.Api.Exceptions;

internal static class ApiErrorPipeline
{
    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages(async statusContext =>
        {
            var context = statusContext.HttpContext;
            await Results.Problem(statusCode: context.Response.StatusCode).ExecuteAsync(context);
        });
        return app;
    }

    public static IApplicationBuilder UseApiAntiforgery(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            if (!HttpMethods.IsGet(context.Request.Method) &&
                !HttpMethods.IsHead(context.Request.Method) &&
                !HttpMethods.IsOptions(context.Request.Method) &&
                !HttpMethods.IsTrace(context.Request.Method))
            {
                var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
                if (!await antiforgery.IsRequestValidAsync(context))
                {
                    await Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Invalid antiforgery token",
                        detail: "Refresh the page and try again.",
                        extensions: new Dictionary<string, object?> { ["code"] = "antiforgery_invalid" })
                        .ExecuteAsync(context);
                    return;
                }
            }

            await next();
        });
    }
}