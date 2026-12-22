namespace OnlineStore.Api.Contracts;

/// <summary>Datos HTTP del comprador y de los productos solicitados.</summary>
public sealed record OrderRequest(string CustomerEmail, OrderItemRequest[] Items);
