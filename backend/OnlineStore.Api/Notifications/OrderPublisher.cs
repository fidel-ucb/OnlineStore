using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Notifications;

/// <summary>Sujeto de Observer que comunica cada venta a sus suscriptores.</summary>
public sealed class OrderPublisher
{
    private readonly HashSet<IOrderObserver> _observers = new(ReferenceEqualityComparer.Instance);

    public void Subscribe(IOrderObserver observer) => _observers.Add(observer);

    public void Unsubscribe(IOrderObserver observer) => _observers.Remove(observer);

    public void Notify(Order order)
    {
        foreach (var observer in _observers.ToArray())
        {
            try
            {
                observer.Update(order);
            }
            catch (Exception)
            {
                // La venta ya está registrada y los demás canales deben recibirla.
                Console.Error.WriteLine($"Falló la notificación de {observer.GetType().Name} para el pedido {order.Id}.");
            }
        }
    }
}
