using System.Globalization;
using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Reports;

/// <summary>Estrategia concreta de Strategy que agrupa los totales por día local de venta.</summary>
public sealed class SalesByDayStrategy : ISalesReportStrategy
{
    public Dictionary<string, decimal> Generate(IReadOnlyList<Order> orders) =>
        orders.GroupBy(order => order.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
            .ToDictionary(group => group.Key, group => group.Sum(order => order.GetTotal()));
}
