using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Reports;

/// <summary>Contrato de Strategy para agrupar ingresos de las ventas registradas.</summary>
public interface ISalesReportStrategy
{
    Dictionary<string, decimal> Generate(IReadOnlyList<Order> orders);
}
