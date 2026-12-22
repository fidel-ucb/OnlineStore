namespace OnlineStore.Api.Notifications;

/// <summary>Servicio adaptado de Adapter que simula el envío sin conectarse a un proveedor.</summary>
public sealed class ExternalEmailService
{
    public void SendEmail(string to, string subject, string body) =>
        Console.WriteLine($"[CORREO SIMULADO]\nPara: {to}\nAsunto: {subject}\nMensaje: {body}");
}
