using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Data;

/// <summary>Administra los productos en memoria y descuenta la compra completa bajo un único bloqueo.</summary>
public sealed class InMemoryInventory : IInventory
{
    private readonly List<Product> _products = [];
    private readonly Lock _gate = new();

    public void RegisterProduct(Product product)
    {
        lock (_gate)
        {
            if (_products.Any(p => p.Id == product.Id))
                throw new InvalidOperationException($"El producto {product.Id} ya está registrado.");

            _products.Add(Snapshot(product));
        }
    }

    public Product GetProduct(int id)
    {
        lock (_gate)
            return Snapshot(Find(id));
    }

    public IReadOnlyList<Product> GetProducts()
    {
        lock (_gate)
            return _products.Select(Snapshot).ToArray();
    }

    public Product Restock(int productId, int quantity)
    {
        lock (_gate)
        {
            var product = Find(productId);
            product.IncreaseStock(quantity);
            return Snapshot(product);
        }
    }

    public void DeductStock(IReadOnlyList<OrderItem> items)
    {
        lock (_gate)
        {
            var requested = items.GroupBy(item => item.Product.Id)
                .Select(group => (Product: Find(group.Key), Quantity: group.Sum(item => item.Quantity)))
                .ToArray();

            // Una línea inválida debe impedir todos los descuentos.
            foreach (var (product, quantity) in requested)
                product.EnsureStock(quantity);

            foreach (var (product, quantity) in requested)
                product.DecreaseStock(quantity);
        }
    }

    private Product Find(int id) => _products.Find(p => p.Id == id)
        ?? throw new KeyNotFoundException($"No existe el producto {id}.");

    private static Product Snapshot(Product product) =>
        new(product.Id, product.Name, product.Price, product.Stock);
}
