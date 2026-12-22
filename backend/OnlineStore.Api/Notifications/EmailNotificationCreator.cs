namespace OnlineStore.Api.Notifications;

/// <summary>Observador concreto y creador de Factory Method para el correo simulado.</summary>
public sealed class EmailNotificationCreator : NotificationCreator
{
    protected override INotificationChannel CreateChannel() => new EmailAdapter(new ExternalEmailService());
}
