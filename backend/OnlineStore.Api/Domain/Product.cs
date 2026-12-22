namespace OnlineStore.Api.Domain;

/// <summary>Protege el precio y las existencias del producto en el subsistema de inventario de Facade.</summary>
public sealed class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(int id, string name, decimal price, int stock)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador del producto debe ser positivo.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es obligatorio.");
        if (price < 0 || stock < 0)
            throw new ArgumentException("El precio y las existencias deben ser cero o mayores.");

        Id = id;
        Name = name.Trim();
        Price = price;
        Stock = stock;
    }

    internal static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser positiva.");
    }

    public bool HasStock(int quantity)
    {
        ValidateQuantity(quantity);
        return Stock >= quantity;
    }

    public void IncreaseStock(int quantity)
    {
        ValidateQuantity(quantity);
        Stock = checked(Stock + quantity);
    }

    internal void EnsureStock(int quantity)
    {
        if (!HasStock(quantity))
            throw new InvalidOperationException($"No hay suficientes existencias de {Name}.");
    }

    public void DecreaseStock(int quantity)
    {
        EnsureStock(quantity);
        Stock -= quantity;
    }
}
