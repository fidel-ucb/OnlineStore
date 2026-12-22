namespace OnlineStore.Api.Contracts;

/// <summary>Unidades que se incorporan al inventario por HTTP.</summary>
public sealed record RestockRequest(int Quantity);
