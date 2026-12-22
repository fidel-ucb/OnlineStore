using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Notifications;

/// <summary>Observador abstracto y creador de Factory Method que prepara la confirmación común.</summary>
public abstract class NotificationCreator : IOrderObserver
{
    public void Update(Order order)
    {
        var message = $"Su pedido número {order.Id} ha sido registrado.";
        var channel = CreateChannel();
        channel.Send(order.CustomerEmail, message);
    }

    protected abstract INotificationChannel CreateChannel();
}
