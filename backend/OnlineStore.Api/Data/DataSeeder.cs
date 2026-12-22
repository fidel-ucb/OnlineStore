using System.Globalization;
using System.Text.Json;
using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Contracts;
using OnlineStore.Api.Domain;
using OnlineStore.Api.Orders;

namespace OnlineStore.Api.Data;

/// <summary>Inicializa el inventario y reconstruye las ventas históricas sin emitir notificaciones.</summary>
public sealed class DataSeeder(IInventory inventory, ISalesRegister register)
{
    /// <summary>Describe un pedido del archivo inicial con fecha relativa al arranque.</summary>
    private sealed record HistoricalOrder(int Id, string CustomerEmail, int DaysAgo,
        string Time, OrderItemRequest[] Items);

    public void Seed(string contentRoot)
    {
        var now = DateTime.Now;
        foreach (var product in Read<Product>(contentRoot, "products.json"))
            inventory.RegisterProduct(product);

        foreach (var entry in Read<HistoricalOrder>(contentRoot, "orders.json"))
        {
            var time = TimeOnly.ParseExact(entry.Time, "HH:mm", CultureInfo.InvariantCulture);
            var date = now.Date.AddDays(-entry.DaysAgo).Add(time.ToTimeSpan());
            var builder = new OrderBuilder().WithCustomer(entry.CustomerEmail);
            foreach (var item in entry.Items)
                builder.AddProduct(inventory.GetProduct(item.ProductId), item.Quantity);

            var order = builder.Build(entry.Id, date > now ? now : date);
            inventory.DeductStock(order.Items);
            register.Register(order);
        }
    }

    private static T[] Read<T>(string contentRoot, string fileName)
    {
        using var file = File.OpenRead(Path.Combine(contentRoot, "Data", fileName));
        return JsonSerializer.Deserialize<T[]>(file, JsonSerializerOptions.Web)
            ?? throw new InvalidDataException($"Se esperaba una lista en {fileName}.");
    }
}
