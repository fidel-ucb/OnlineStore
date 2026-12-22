namespace OnlineStore.Api.Notifications;

/// <summary>Producto de Factory Method e interfaz objetivo de Adapter para enviar avisos.</summary>
public interface INotificationChannel
{
    void Send(string recipient, string message);
}
