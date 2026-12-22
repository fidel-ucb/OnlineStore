namespace OnlineStore.Api.Middleware;

/// <summary>Convierte errores de solicitud y del dominio en respuestas JSON para el cliente.</summary>
public sealed class ExceptionMiddleware
{
    internal const string InvalidRequest = "Revise el identificador, el formato JSON y los campos permitidos.";
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception error) when (!context.Response.HasStarted)
        {
            var (status, message) = error switch
            {
                BadHttpRequestException => (400, InvalidRequest),
                ArgumentException => (400, error.Message),
                OverflowException => (400, "La cantidad o el importe supera el límite permitido."),
                KeyNotFoundException => (404, error.Message),
                InvalidOperationException => (409, error.Message),
                _ => (500, "No se pudo completar la solicitud.")
            };
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { message });
        }
    }
}
