namespace OnlineStore.Api.Notifications;

/// <summary>Observador que crea el canal de confirmación dentro de la aplicación.</summary>
public sealed class InAppNotificationCreator : NotificationCreator
{
    protected override INotificationChannel CreateChannel() => new InAppNotification();
}
