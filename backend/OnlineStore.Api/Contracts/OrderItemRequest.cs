namespace OnlineStore.Api.Contracts;

/// <summary>Identificador y cantidad solicitada sin información de precios.</summary>
public sealed record OrderItemRequest(int ProductId, int Quantity);
