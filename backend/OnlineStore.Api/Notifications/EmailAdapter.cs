namespace OnlineStore.Api.Notifications;

/// <summary>Adaptador de objeto y producto concreto de Factory Method que traduce el envío al proveedor.</summary>
public sealed class EmailAdapter : INotificationChannel
{
    private readonly ExternalEmailService _service;

    public EmailAdapter(ExternalEmailService service)
    {
        _service = service;
    }

    public string? Send(string recipient, string message)
    {
        _service.SendEmail(recipient, "Confirmación de compra", message);
        return null;
    }
}
