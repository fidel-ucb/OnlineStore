# OnlineStore — Modelo general de clases

El backend reúne 25 tipos principales en siete espacios de nombres. Para seguir una compra, empieza por `OrdersController.PlaceOrder`. Para seguir los ingresos de esa venta, parte de `ReportsController`.

```mermaid
classDiagram
    direction TB

    namespace Domain {
        class Order {
            +int Id
            +string CustomerEmail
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
            +decimal Price
            +int Stock
            +Product(int id, string name, decimal price, int stock)
            ~ValidateQuantity(int quantity) void$
            +HasStock(int quantity) bool
            +IncreaseStock(int quantity) void
            ~EnsureStock(int quantity) void
            +DecreaseStock(int quantity) void
        }
    }

    namespace Abstractions {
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
    }

    namespace Data {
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
    }

    namespace Orders {
        class OrderBuilder {
            -string _customerEmail
            -readonly ProductMap _products
            +OrderBuilder()
            +WithCustomer(string email) OrderBuilder
            +AddProduct(Product product, int quantity) OrderBuilder
            +Build(int id) Order
            ~Build(int id, DateTime? date) Order
        }
        class OrderFacade {
            -readonly IInventory _inventory
            -readonly ISalesRegister _salesRegister
            -readonly OrderPublisher _publisher
            -readonly Lock _purchaseLock
            +OrderFacade(IInventory inventory, ISalesRegister salesRegister, OrderPublisher publisher)
            +PlaceOrder(string customerEmail, OrderQuantities items) Order
        }
    }

    namespace Notifications {
        class ConsoleNotification {
            +ConsoleNotification()
            +Send(string recipient, string message) void
        }
        class ConsoleNotificationCreator {
            +ConsoleNotificationCreator()
            #CreateChannel() INotificationChannel
        }
        class EmailAdapter {
            -readonly ExternalEmailService _service
            +EmailAdapter(ExternalEmailService service)
            +Send(string recipient, string message) void
        }
        class EmailNotificationCreator {
            +EmailNotificationCreator()
            #CreateChannel() INotificationChannel
        }
        class ExternalEmailService {
            +ExternalEmailService()
            +SendEmail(string to, string subject, string body) void
        }
        class INotificationChannel {
            <<interface>>
            +Send(string recipient, string message) void
        }
        class IOrderObserver {
            <<interface>>
            +Update(Order order) void
        }
        class NotificationCreator {
            <<abstract>>
            #NotificationCreator()
            +Update(Order order) void
            #CreateChannel() INotificationChannel*
        }
        class OrderPublisher {
            -readonly HashSet~IOrderObserver~ _observers
            +OrderPublisher()
            +Subscribe(IOrderObserver observer) void
            +Unsubscribe(IOrderObserver observer) void
            +Notify(Order order) void
        }
    }

    namespace Reports {
        class ISalesReportStrategy {
            <<interface>>
            +Generate(IReadOnlyList~Order~ orders) ReportData
        }
        class SalesByDayStrategy {
            +SalesByDayStrategy()
            +Generate(IReadOnlyList~Order~ orders) ReportData
        }
        class SalesByProductStrategy {
            +SalesByProductStrategy()
            +Generate(IReadOnlyList~Order~ orders) ReportData
        }
        class SalesReportService {
            -readonly ISalesRegister _salesRegister
            +SalesReportService(ISalesRegister salesRegister)
            +Generate(ISalesReportStrategy strategy) ReportData
        }
    }

    namespace Controllers {
        class OrdersController {
            +OrdersController(OrderFacade facade, ISalesRegister register)
            +PlaceOrder(OrderRequest request) IActionResult
            +GetOrders() IActionResult
            -OrderResponse(Order order, string? message = null) object$
        }
        class ProductsController {
            +ProductsController(IInventory inventory)
            +GetProducts() IActionResult
            +GetProduct(int id) IActionResult
            +RegisterProduct(ProductRequest request) IActionResult
            +Restock(int id, RestockRequest request) IActionResult
        }
        class ReportsController {
            +ReportsController(SalesReportService service)
            +GetSalesByProduct() IActionResult
            +GetSalesByDay() IActionResult
        }
    }

    Order "1" *-- "1..*" OrderItem : crea y contiene
    OrderItem --> "1" Product : referencia
    Order ..> Product : recibe al construir
    IInventory <|.. InMemoryInventory
    ISalesRegister <|.. InMemorySalesRegister
    InMemoryInventory --> "0..*" Product : almacena
    InMemorySalesRegister --> "0..*" Order : registra
    IInventory ..> OrderItem : recibe para descontar
    OrderFacade --> "1" IInventory : consulta y descuenta
    OrderFacade --> "1" ISalesRegister : obtiene ID y registra
    OrderFacade --> "1" OrderPublisher : publica mediante
    OrderFacade ..> OrderBuilder : crea
    OrderFacade ..> Product : obtiene del inventario
    OrderFacade ..> Order : procesa y devuelve
    OrderBuilder --> "0..*" Product : conserva por ID
    OrderBuilder ..> Order : crea
    OrderPublisher --> "0..*" IOrderObserver : suscriptores
    OrderPublisher ..> Order : comunica
    IOrderObserver ..> Order : recibe
    IOrderObserver <|.. NotificationCreator
    NotificationCreator ..> Order : lee
    NotificationCreator <|-- EmailNotificationCreator
    NotificationCreator <|-- ConsoleNotificationCreator
    NotificationCreator ..> INotificationChannel : invoca Send
    EmailNotificationCreator ..> EmailAdapter : crea
    EmailNotificationCreator ..> ExternalEmailService : crea
    ConsoleNotificationCreator ..> ConsoleNotification : crea
    INotificationChannel <|.. EmailAdapter
    INotificationChannel <|.. ConsoleNotification
    EmailAdapter --> "1" ExternalEmailService : adapta
    SalesReportService --> "1" ISalesRegister : consulta
    SalesReportService ..> ISalesReportStrategy : ejecuta
    ISalesReportStrategy <|.. SalesByProductStrategy
    ISalesReportStrategy <|.. SalesByDayStrategy
    ISalesReportStrategy ..> Order : procesa
    SalesByDayStrategy ..> Order : suma totales
    SalesByProductStrategy ..> OrderItem : suma subtotales
    SalesByProductStrategy ..> Product : lee ID y nombre
    ProductsController --> "1" IInventory : administra
    ProductsController ..> Product : crea
    OrdersController --> "1" OrderFacade : solicita compra
    OrdersController --> "1" ISalesRegister : consulta historial
    OrdersController ..> Product : valida cantidades
    OrdersController ..> Order : transforma en respuesta
    ReportsController --> "1" SalesReportService : solicita reporte
    ReportsController ..> SalesByProductStrategy : crea
    ReportsController ..> SalesByDayStrategy : crea
```

El prefijo `~` representa de forma aproximada la visibilidad `internal` de C#, cuyo alcance es el ensamblado.

Alias de tipos usados en las firmas y los campos del diagrama

- `ProductMap` equivale a `Dictionary<int, (Product Product, int Quantity)>`.
- `ProductEntries` equivale a `IReadOnlyCollection<(Product Product, int Quantity)>`.
- `OrderQuantities` equivale a `Dictionary<int, int>`.
- `ReportData` equivale a `Dictionary<string, decimal>`.

## Lectura del modelo

- `+` público, `-` privado y `#` protegido. El sufijo `$` identifica operaciones estáticas y `*` operaciones abstractas. Los constructores sin parámetros son implícitos en C#. Las cinco interfaces definen contratos. La única clase abstracta es `NotificationCreator`.
- Las propiedades públicas de dominio son de solo lectura, salvo `Stock`, cuyo setter es privado. `readonly` impide reasignar un campo. Los controladores conservan las dependencias recibidas en sus constructores primarios.
- Las asociaciones indican referencias conservadas y las dependencias indican uso temporal. El rombo negro en `Order` expresa la propiedad exclusiva de sus líneas. Ningún servicio inyectado comparte ese vínculo.

## Alcance

Se omiten los contratos HTTP y las clases del framework como nodos para centrar la vista en las colaboraciones del backend. Sus nombres se conservan en las firmas. `Program`, `ServiceRegistration`, `DataSeeder` y `ExceptionMiddleware` se ocupan del arranque, la configuración, la carga inicial y los errores. La [vista DIP](08-dependency-inversion.md) incluye la carga inicial. React pertenece al frontend.
