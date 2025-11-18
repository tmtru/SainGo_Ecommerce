using Application.Dtos.Common;
using System.Text.Json;
public class CustomUnauthorizedMiddleware
{
    private readonly RequestDelegate _next;
    public CustomUnauthorizedMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var originalBody = context.Response.Body;
        using var newBody = new MemoryStream();
        context.Response.Body = newBody;

        try
        {
            await _next(context);
            if (context.Response.StatusCode == 401)
            {
                var response = new ApiResponse<object>(
                    false,
                    "Unauthorized access",
                    null,
                    401
                );

                context.Response.Body = originalBody;
                context.Response.StatusCode = 200; 
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(response);
                return;
            }
            newBody.Seek(0, SeekOrigin.Begin);
            await newBody.CopyToAsync(originalBody);
        }
        catch (Exception)
        {

            context.Response.Body = originalBody;
            throw; 
        }
    }
}

