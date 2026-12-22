using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Abstractions;

/// <summary>Contrato del inventario utilizado por Facade para descontar una compra completa.</summary>
public interface IInventory
{
    void RegisterProduct(Product product);
    Product GetProduct(int id);
    IReadOnlyList<Product> GetProducts();
    Product Restock(int productId, int quantity);
    void DeductStock(IReadOnlyList<OrderItem> items);
}
