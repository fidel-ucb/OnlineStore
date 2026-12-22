# OnlineStore — Facade

Coordinar la compra desde una operación y separar el procesamiento del pedido de la comunicación HTTP.

```mermaid
classDiagram
    direction TB
    class OrdersController {
        +OrdersController(OrderFacade facade, ISalesRegister register)
        +PlaceOrder(OrderRequest request) IActionResult
        +GetOrders() IActionResult
        -OrderResponse(Order order, string? message = null) object$
    }
    class OrderFacade {
        -readonly IInventory _inventory
        -readonly ISalesRegister _salesRegister
        -readonly OrderPublisher _publisher
        -readonly Lock _purchaseLock
        +OrderFacade(IInventory inventory, ISalesRegister salesRegister, OrderPublisher publisher)
        +PlaceOrder(string customerEmail, OrderQuantities items) Order
    }
    class IInventory {
        <<interface>>
        +GetProduct(int id) Product
        +DeductStock(IReadOnlyList~OrderItem~ items) void
    }
    class ISalesRegister {
        <<interface>>
        +GetNextId() int
        +Register(Order order) void
        +GetOrders() IReadOnlyList~Order~
    }
    class OrderBuilder {
        -string _customerEmail
        -readonly ProductMap _products
        +OrderBuilder()
        +WithCustomer(string email) OrderBuilder
        +AddProduct(Product product, int quantity) OrderBuilder
        +Build(int id) Order
        ~Build(int id, DateTime? date) Order
    }
    class OrderPublisher {
        +Notify(Order order) void
    }
    class Order {
        +int Id
        +IReadOnlyList~OrderItem~ Items
        ~Order(int id, string customerEmail, ProductEntries products, DateTime? date = null)
        +GetTotal() decimal
    }
    class Product {
        +int Id
        +decimal Price
        +int Stock
        ~ValidateQuantity(int quantity) void$
    }

    Order ..> Product : recibe al construir
    OrderFacade --> "1" IInventory : consulta y descuenta
    OrderFacade --> "1" ISalesRegister : obtiene ID y registra
    OrderFacade --> "1" OrderPublisher : publica mediante
    OrderFacade ..> OrderBuilder : crea
    OrderFacade ..> Product : obtiene del inventario
    OrderFacade ..> Order : procesa y devuelve
    OrderBuilder --> "0..*" Product : conserva por ID
    OrderBuilder ..> Order : crea
    OrderPublisher ..> Order : comunica
    OrdersController --> "1" OrderFacade : solicita compra
    OrdersController --> "1" ISalesRegister : consulta historial
    OrdersController ..> Product : valida cantidades
    OrdersController ..> Order : transforma en respuesta
```

El prefijo `~` representa de forma aproximada la visibilidad `internal` de C#, cuyo alcance es el ensamblado.

Alias de tipos usados en las firmas y los campos del diagrama

- `ProductMap` equivale a `Dictionary<int, (Product Product, int Quantity)>`.
- `ProductEntries` equivale a `IReadOnlyCollection<(Product Product, int Quantity)>`.
- `OrderQuantities` equivale a `Dictionary<int, int>`.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `OrdersController` |
| Facade | `OrderFacade` |
| Subsistema de inventario | `IInventory` |
| Subsistema de ventas | `ISalesRegister` |
| Construcción de pedidos | `OrderBuilder` |
| Publicación de avisos | `OrderPublisher` |
| Resultado | `Order` |
| Producto del inventario | `Product` |

## Relaciones y decisiones

El controlador valida las cantidades individuales antes de consolidarlas por ID. Conserva la fachada para compras y el registro para consultar directamente el historial. La fachada mantiene tres colaboradores por inyección y crea un constructor temporal por compra.

1. `PlaceOrder` obtiene los productos de `IInventory` y añade cada cantidad al constructor fluido.
2. Solicita el siguiente identificador con `GetNextId()` y construye la orden. El constructor de `Order` comprueba el total antes de modificar existencias.
3. `DeductStock` comprueba el conjunto completo antes de descontar. Si falla la disponibilidad, los saldos quedan intactos.
4. Registra la venta y libera el bloqueo de compra.
5. Llama a `Notify(order)` y devuelve la orden.
