namespace OnlineStore.Api.Notifications;

/// <summary>Producto de Factory Method e interfaz objetivo de Adapter para enviar avisos.</summary>
public interface INotificationChannel
{
    /// <returns>El texto para el comprador en la aplicación, o null si el canal no lo proporciona.</returns>
    string? Send(string recipient, string message);
}
