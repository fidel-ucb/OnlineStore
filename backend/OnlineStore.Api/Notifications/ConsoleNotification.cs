namespace OnlineStore.Api.Notifications;

/// <summary>Producto concreto de Factory Method que presenta el aviso en consola.</summary>
public sealed class ConsoleNotification : INotificationChannel
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[NOTIFICACIÓN DE CONSOLA]\nPara: {recipient}\n{message}");
}
