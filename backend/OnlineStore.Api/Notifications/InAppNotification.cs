namespace OnlineStore.Api.Notifications;

/// <summary>Devuelve la confirmación para mostrarla en el comprobante de la compra actual.</summary>
public sealed class InAppNotification : INotificationChannel
{
    public string Send(string recipient, string message) => message;
}
