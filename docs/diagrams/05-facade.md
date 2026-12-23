# OnlineStore — Facade

La vista se limita al procesamiento de una compra mediante `PlaceOrder`. La consulta del historial utiliza otra operación del controlador.

```mermaid
classDiagram
    direction TB

    class OrdersController {
        +PlaceOrder(OrderRequest request) IActionResult
    }
    class OrderFacade {
        +PlaceOrder(string customerEmail, OrderQuantities items) OrderResult
    }
    class IInventory {
        <<interface>>
        +GetProduct(int id) Product
        +DeductStock(IReadOnlyList~OrderItem~ items) void
    }
    class OrderBuilder {
        +WithCustomer(string email) OrderBuilder
        +AddProduct(Product product, int quantity) OrderBuilder
        +Build(int id) Order
    }
    class ISalesRegister {
        <<interface>>
        +GetNextId() int
        +Register(Order order) void
    }
    class OrderPublisher {
        +Notify(Order order) string?
    }

    OrdersController --> "1" OrderFacade
    IInventory "1" <-- OrderFacade
    OrderFacade ..> OrderBuilder : crea
    OrderFacade --> "1" ISalesRegister
    OrderFacade --> "1" OrderPublisher
```

- `OrderQuantities` equivale a `Dictionary<int, int>`.
- `OrderResult` representa la tupla `(Order Order, string? Message)` de la fachada.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `OrdersController` |
| Facade | `OrderFacade` |
| Subsistema de inventario | `IInventory` |
| Subsistema de ventas | `ISalesRegister` |
| Construcción de pedidos | `OrderBuilder` |
| Publicación de avisos | `OrderPublisher` |

## Relaciones y decisiones

El controlador valida las cantidades individuales antes de consolidarlas por ID. La fachada recibe tres colaboradores por inyección y crea un `OrderBuilder` para cada compra.

1. `PlaceOrder` obtiene los productos de `IInventory` y añade cada cantidad al constructor fluido.
2. Solicita el siguiente identificador con `GetNextId()` y construye la orden. El constructor de `Order` comprueba el total antes de modificar existencias.
3. `DeductStock` comprueba el conjunto completo antes de descontar. Si falla la disponibilidad, los saldos quedan intactos.
4. Registra la venta y libera el bloqueo de compra.
5. Llama a `Notify(order)` y devuelve la orden junto con el mensaje opcional. `OrdersController` incluye el aviso en `message` cuando está disponible.
