using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Data;

/// <summary>Conserva las ventas en memoria y controla la unicidad de sus identificadores.</summary>
public sealed class InMemorySalesRegister : ISalesRegister
{
    private readonly List<Order> _orders = [];
    private int _lastId;

    public int GetNextId()
    {
        lock (_orders)
            return checked(_lastId + 1);
    }

    public void Register(Order order)
    {
        lock (_orders)
        {
            if (_orders.Any(existing => existing.Id == order.Id))
                throw new InvalidOperationException($"El pedido {order.Id} ya está registrado.");

            _orders.Add(order);
            _lastId = Math.Max(_lastId, order.Id);
        }
    }

    public IReadOnlyList<Order> GetOrders()
    {
        lock (_orders)
            return _orders.ToArray();
    }
}
