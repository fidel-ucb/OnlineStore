namespace OnlineStore.Api.Contracts;

/// <summary>Datos HTTP para registrar un producto.</summary>
public sealed record ProductRequest(int Id, string Name, decimal Price, int Stock);
