# OnlineStore — Strategy

Cambiar el criterio de agrupación de ingresos en cada solicitud de reporte.

```mermaid
classDiagram
    direction TB

    class ReportsController {
        +GetSalesByProduct() IActionResult
        +GetSalesByDay() IActionResult
    }
    class SalesByProductStrategy {
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class SalesReportService {
        +Generate(ISalesReportStrategy strategy) ReportData
    }
    class SalesByDayStrategy {
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class ISalesReportStrategy {
        <<interface>>
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }

    ReportsController ..> SalesByProductStrategy : crea
    ReportsController --> "1" SalesReportService
    ReportsController ..> SalesByDayStrategy : crea
    SalesByProductStrategy ..|> ISalesReportStrategy
    SalesReportService ..> ISalesReportStrategy
    SalesByDayStrategy ..|> ISalesReportStrategy
```

- `ReportData` equivale a `Dictionary<string, decimal>`.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `ReportsController` |
| Context | `SalesReportService` |
| Strategy | `ISalesReportStrategy` |
| ConcreteStrategy | `SalesByProductStrategy` |
| ConcreteStrategy | `SalesByDayStrategy` |

## Relaciones y decisiones

El controlador instancia la estrategia correspondiente a cada ruta. El servicio conserva el registro de ventas, visible en la [figura general](01-general.md), y entrega el resultado de `GetOrders()` a la estrategia recibida como parámetro de `Generate`. La dependencia discontinua del contexto hacia `ISalesReportStrategy` expresa que la estrategia solo se utiliza durante la llamada.

- **Por producto**, la clave combina ID y nombre. La estrategia suma `GetSubtotal()` a partir del precio histórico de cada línea.
- **Por día**, la clave usa la fecha local de venta en formato `yyyy-MM-dd`. La estrategia suma `GetTotal()` de cada orden.
