# OnlineStore — Inversión de dependencias (DIP)

Mostrar qué consumidores usan los contratos de inventario y ventas y qué clases los implementan en memoria.

```mermaid
classDiagram
    direction TB
    class ProductsController {
        +ProductsController(IInventory inventory)
        +GetProducts() IActionResult
        +GetProduct(int id) IActionResult
        +RegisterProduct(ProductRequest request) IActionResult
        +Restock(int id, RestockRequest request) IActionResult
    }
    class OrdersController {
        +OrdersController(OrderFacade facade, ISalesRegister register)
        +PlaceOrder(OrderRequest request) IActionResult
        +GetOrders() IActionResult
    }
    class OrderFacade {
        -readonly IInventory _inventory
        -readonly ISalesRegister _salesRegister
        +OrderFacade(IInventory inventory, ISalesRegister salesRegister, OrderPublisher publisher)
        +PlaceOrder(string customerEmail, OrderQuantities items) Order
    }
    class SalesReportService {
        -readonly ISalesRegister _salesRegister
        +SalesReportService(ISalesRegister salesRegister)
        +Generate(ISalesReportStrategy strategy) ReportData
    }
    class DataSeeder {
        +DataSeeder(IInventory inventory, ISalesRegister register)
        +Seed(string contentRoot) void
    }
    class IInventory {
        <<interface>>
        +RegisterProduct(Product product) void
        +GetProduct(int id) Product
        +GetProducts() IReadOnlyList~Product~
        +Restock(int productId, int quantity) Product
        +DeductStock(IReadOnlyList~OrderItem~ items) void
    }
    class ISalesRegister {
        <<interface>>
        +GetNextId() int
        +Register(Order order) void
        +GetOrders() IReadOnlyList~Order~
    }
    class InMemoryInventory {
        -readonly List~Product~ _products
        -readonly Lock _gate
        +InMemoryInventory()
        +RegisterProduct(Product product) void
        +GetProduct(int id) Product
        +GetProducts() IReadOnlyList~Product~
        +Restock(int productId, int quantity) Product
        +DeductStock(IReadOnlyList~OrderItem~ items) void
        -Find(int id) Product
        -Snapshot(Product product) Product$
    }
    class InMemorySalesRegister {
        -readonly List~Order~ _orders
        -int _lastId
        +InMemorySalesRegister()
        +GetNextId() int
        +Register(Order order) void
        +GetOrders() IReadOnlyList~Order~
    }

    IInventory <|.. InMemoryInventory
    ISalesRegister <|.. InMemorySalesRegister
    OrderFacade --> "1" IInventory : consulta y descuenta
    OrderFacade --> "1" ISalesRegister : obtiene ID y registra
    SalesReportService --> "1" ISalesRegister : consulta
    ProductsController --> "1" IInventory : administra
    OrdersController --> "1" OrderFacade : solicita compra
    OrdersController --> "1" ISalesRegister : consulta historial
    DataSeeder --> "1" IInventory : carga y descuenta
    DataSeeder --> "1" ISalesRegister : registra históricos
```

Alias de tipos usados en las firmas y los campos del diagrama

- `OrderQuantities` equivale a `Dictionary<int, int>`.
- `ReportData` equivale a `Dictionary<string, decimal>`.

## Registro en el contenedor

Fragmento de [ServiceRegistration.AddStoreServices](../../backend/OnlineStore.Api/Configuration/ServiceRegistration.cs).

```csharp
services.AddSingleton<IInventory, InMemoryInventory>();
services.AddSingleton<ISalesRegister, InMemorySalesRegister>();
```

La **inversión de dependencias** determina hacia dónde apuntan las dependencias del código. Los consumidores utilizan interfaces y las implementaciones en memoria realizan esos contratos. `OrdersController` consulta el historial mediante `ISalesRegister` y delega las compras en la fachada.

La **inyección de dependencias** es el mecanismo que entrega los colaboradores por constructor. Las asociaciones representan referencias conservadas. El contenedor comparte una instancia por contrato durante la ejecución. `DataSeeder` usa ambas al iniciar el servidor.

El inventario devuelve copias y valida todo el pedido bajo el mismo bloqueo que aplica los descuentos. El registro controla los identificadores y entrega copias de la lista de ventas. Estas garantías forman parte del comportamiento que necesitan los consumidores.
