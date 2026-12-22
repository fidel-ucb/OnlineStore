namespace OnlineStore.Api.Notifications;

/// <summary>Observador concreto y creador de Factory Method para la salida de consola.</summary>
public sealed class ConsoleNotificationCreator : NotificationCreator
{
    protected override INotificationChannel CreateChannel() => new ConsoleNotification();
}
