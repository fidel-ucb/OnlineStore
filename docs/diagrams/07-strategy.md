# OnlineStore — Strategy

Cambiar el criterio de agrupación de ingresos en cada solicitud de reporte.

```mermaid
classDiagram
    direction TB
    class ReportsController {
        +ReportsController(SalesReportService service)
        +GetSalesByProduct() IActionResult
        +GetSalesByDay() IActionResult
    }
    class SalesReportService {
        -readonly ISalesRegister _salesRegister
        +SalesReportService(ISalesRegister salesRegister)
        +Generate(ISalesReportStrategy strategy) ReportData
    }
    class ISalesReportStrategy {
        <<interface>>
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class SalesByProductStrategy {
        +SalesByProductStrategy()
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class SalesByDayStrategy {
        +SalesByDayStrategy()
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class ISalesRegister {
        <<interface>>
        +GetOrders() IReadOnlyList~Order~
    }
    class Order {
        +DateTime Date
        +IReadOnlyList~OrderItem~ Items
        ~Order(int id, string customerEmail, ProductEntries products, DateTime? date = null)
        +GetTotal() decimal
    }
    class OrderItem {
        +Product Product
        +int Quantity
        +decimal UnitPrice
        +OrderItem(Product product, int quantity)
        +GetSubtotal() decimal
    }
    class Product {
        +int Id
        +string Name
    }

    Order "1" *-- "1..*" OrderItem : crea y contiene
    OrderItem --> "1" Product : referencia
    SalesReportService --> "1" ISalesRegister : consulta
    SalesReportService ..> ISalesReportStrategy : ejecuta
    ISalesReportStrategy <|.. SalesByProductStrategy
    ISalesReportStrategy <|.. SalesByDayStrategy
    ISalesReportStrategy ..> Order : procesa
    SalesByDayStrategy ..> Order : suma totales
    SalesByProductStrategy ..> OrderItem : suma subtotales
    SalesByProductStrategy ..> Product : lee ID y nombre
    ReportsController --> "1" SalesReportService : solicita reporte
    ReportsController ..> SalesByProductStrategy : crea
    ReportsController ..> SalesByDayStrategy : crea
```

El prefijo `~` representa de forma aproximada la visibilidad `internal` de C#, cuyo alcance es el ensamblado.

Alias de tipos usados en las firmas y los campos del diagrama

- `ProductEntries` equivale a `IReadOnlyCollection<(Product Product, int Quantity)>`.
- `ReportData` equivale a `Dictionary<string, decimal>`.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `ReportsController` |
| Context | `SalesReportService` |
| Strategy | `ISalesReportStrategy` |
| ConcreteStrategy | `SalesByProductStrategy` |
| ConcreteStrategy | `SalesByDayStrategy` |
| Fuente de ventas | `ISalesRegister` |
| Venta registrada | `Order` |
| Línea histórica | `OrderItem` |
| Identidad del producto | `Product` |

## Relaciones y decisiones

El controlador instancia la estrategia correspondiente a cada ruta. El servicio conserva el registro de ventas y entrega el resultado de `GetOrders()` a la estrategia recibida como parámetro de `Generate`. La flecha discontinua expresa que la estrategia solo se utiliza durante la llamada.

- **Por producto**, la clave combina ID y nombre. La estrategia suma `GetSubtotal()` a partir del precio histórico de cada línea.
- **Por día**, la clave usa la fecha local de venta en formato `yyyy-MM-dd`. La estrategia suma `GetTotal()` de cada orden.
