namespace OnlineStore.Api.Domain;

/// <summary>Línea inmutable del producto de Builder que conserva el precio de compra.</summary>
public sealed class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public OrderItem(Product product, int quantity)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product), "El producto es obligatorio.");
        Product.ValidateQuantity(quantity);
        Product = product;
        Quantity = quantity;
        UnitPrice = product.Price;
    }

    public decimal GetSubtotal() => Quantity * UnitPrice;
}
