using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Domain;
using OnlineStore.Api.Notifications;

namespace OnlineStore.Api.Orders;

/// <summary>Fachada de compra y cliente de Builder que coordina inventario, ventas y notificaciones.</summary>
public sealed class OrderFacade
{
    private readonly IInventory _inventory;
    private readonly ISalesRegister _salesRegister;
    private readonly OrderPublisher _publisher;
    private readonly Lock _purchaseLock = new();

    public OrderFacade(IInventory inventory, ISalesRegister salesRegister, OrderPublisher publisher)
    {
        _inventory = inventory;
        _salesRegister = salesRegister;
        _publisher = publisher;
    }

    public (Order Order, string? Message) PlaceOrder(string customerEmail, Dictionary<int, int> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        Order order;
        lock (_purchaseLock)
        {
            var builder = new OrderBuilder().WithCustomer(customerEmail);
            foreach (var (id, quantity) in items)
                builder.AddProduct(_inventory.GetProduct(id), quantity);

            order = builder.Build(_salesRegister.GetNextId());
            _inventory.DeductStock(order.Items);
            _salesRegister.Register(order);
        }

        return (order, _publisher.Notify(order));
    }
}
