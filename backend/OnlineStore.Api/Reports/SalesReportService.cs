using OnlineStore.Api.Abstractions;

namespace OnlineStore.Api.Reports;

/// <summary>Contexto de Strategy que entrega las ventas al algoritmo recibido en cada consulta.</summary>
public sealed class SalesReportService
{
    private readonly ISalesRegister _salesRegister;

    public SalesReportService(ISalesRegister salesRegister)
    {
        _salesRegister = salesRegister;
    }

    public Dictionary<string, decimal> Generate(ISalesReportStrategy strategy) =>
        strategy.Generate(_salesRegister.GetOrders());
}
