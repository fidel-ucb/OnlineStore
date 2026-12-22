using System.Net.Mail;

namespace OnlineStore.Api.Domain;

/// <summary>Producto de Builder que crea sus propias líneas y calcula el importe de la compra.</summary>
public sealed class Order
{
    public int Id { get; }
    public string CustomerEmail { get; }
    public DateTime Date { get; }
    public IReadOnlyList<OrderItem> Items { get; }

    internal Order(int id, string customerEmail,
        IReadOnlyCollection<(Product Product, int Quantity)> products, DateTime? date = null)
    {
        if (id <= 0)
            throw new ArgumentException("El identificador del pedido debe ser positivo.");
        if (!MailAddress.TryCreate(customerEmail, out var address) || address.Address != customerEmail)
            throw new ArgumentException("El correo del comprador debe ser válido.");
        if (products.Count == 0)
            throw new ArgumentException("El pedido debe incluir al menos un producto.");

        Id = id;
        CustomerEmail = customerEmail;
        Date = date ?? DateTime.Now;
        Items = products.Select(item => new OrderItem(item.Product, item.Quantity)).ToList().AsReadOnly();
        // Detectar importes fuera del rango decimal antes de descontar existencias.
        _ = GetTotal();
    }

    public decimal GetTotal() => Items.Sum(item => item.GetSubtotal());
}
