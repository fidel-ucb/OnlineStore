using Microsoft.AspNetCore.Mvc;
using OnlineStore.Api.Reports;

namespace OnlineStore.Api.Controllers;

/// <summary>Cliente de Strategy que selecciona el algoritmo solicitado en cada ruta.</summary>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController(SalesReportService service) : ControllerBase
{
    [HttpGet("by-product")]
    public IActionResult GetSalesByProduct() => Ok(service.Generate(new SalesByProductStrategy()));

    [HttpGet("by-day")]
    public IActionResult GetSalesByDay() => Ok(service.Generate(new SalesByDayStrategy()));
}
