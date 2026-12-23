using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Notifications;

/// <summary>Contrato Observer para recibir una orden registrada.</summary>
public interface IOrderObserver
{
    /// <returns>El aviso opcional para el comprador de esta orden.</returns>
    string? Update(Order order);
}
