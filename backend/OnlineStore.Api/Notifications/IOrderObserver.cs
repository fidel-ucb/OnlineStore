using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Notifications;

/// <summary>Contrato Observer para recibir una orden registrada.</summary>
public interface IOrderObserver
{
    void Update(Order order);
}
