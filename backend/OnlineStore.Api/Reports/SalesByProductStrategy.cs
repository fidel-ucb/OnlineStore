using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Reports;

/// <summary>Estrategia concreta de Strategy que suma los subtotales históricos por producto.</summary>
public sealed class SalesByProductStrategy : ISalesReportStrategy
{
    public Dictionary<string, decimal> Generate(IReadOnlyList<Order> orders) =>
        orders.SelectMany(order => order.Items)
            .GroupBy(item => $"{item.Product.Id} - {item.Product.Name}")
            .ToDictionary(group => group.Key, group => group.Sum(item => item.GetSubtotal()));
}
