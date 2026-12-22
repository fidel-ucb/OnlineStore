using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Orders;

/// <summary>Builder fluido que reúne al comprador y consolida las cantidades de cada producto.</summary>
public sealed class OrderBuilder
{
    private string _customerEmail = string.Empty;
    private readonly Dictionary<int, (Product Product, int Quantity)> _products = [];

    public OrderBuilder WithCustomer(string email)
    {
        _customerEmail = email;
        return this;
    }

    public OrderBuilder AddProduct(Product product, int quantity)
    {
        Product.ValidateQuantity(quantity);
        _products[product.Id] = _products.TryGetValue(product.Id, out var existing)
            ? (existing.Product, checked(existing.Quantity + quantity))
            : (product, quantity);
        return this;
    }

    public Order Build(int id) => Build(id, null);

    internal Order Build(int id, DateTime? date) => new(id, _customerEmail, _products.Values, date);
}
