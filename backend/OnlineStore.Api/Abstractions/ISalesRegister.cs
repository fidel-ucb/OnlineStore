using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Abstractions;

/// <summary>Contrato para registrar ventas, consultar el historial y determinar el siguiente número.</summary>
public interface ISalesRegister
{
    int GetNextId();
    void Register(Order order);
    IReadOnlyList<Order> GetOrders();
}
