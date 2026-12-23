# OnlineStore — Modelo general de clases

Esta vista selectiva reúne 16 tipos y 17 relaciones del backend. Los tres controladores permiten seguir las operaciones de catálogo, compra y reportes hasta sus principales colaboradores.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB

    class ReportsController
    class SalesReportService
    class ISalesReportStrategy {
        <<interface>>
    }
    class ISalesRegister {
        <<interface>>
    }
    class InMemorySalesRegister
    class OrdersController
    class OrderFacade
    class OrderBuilder
    class Order
    class OrderItem
    class Product
    class ProductsController
    class IInventory {
        <<interface>>
    }
    class InMemoryInventory
    class OrderPublisher
    class IOrderObserver {
        <<interface>>
    }

    ReportsController --> "1" SalesReportService
    SalesReportService ..> ISalesReportStrategy
    SalesReportService --> "1" ISalesRegister
    OrdersController --> "1" OrderFacade
    OrderFacade --> "1" ISalesRegister
    OrderFacade ..> OrderBuilder : crea
    OrderFacade --> "1" IInventory
    OrderFacade --> "1" OrderPublisher
    ProductsController --> "1" IInventory
    ISalesRegister <|.. InMemorySalesRegister
    InMemorySalesRegister --> "0..*" Order
    OrderBuilder ..> Order : crea
    Order "1" *-- "1..*" OrderItem
    OrderItem --> "1" Product
    IInventory <|.. InMemoryInventory
    InMemoryInventory --> "0..*" Product
    OrderPublisher --> "0..*" IOrderObserver
```

## Lectura del modelo

- **Compra.** `OrdersController` utiliza `OrderFacade`. La fachada crea un `OrderBuilder` por compra y conserva referencias al inventario, al registro de ventas y al publicador.
- **Dominio.** El rombo negro indica que cada `Order` contiene una o más líneas propias. Cada `OrderItem` referencia un solo `Product`.
- **Almacenamiento.** Las realizaciones de `IInventory` e `ISalesRegister` identifican las implementaciones en memoria. Los consumidores se asocian con los contratos.
- **Avisos y reportes.** `OrderPublisher` conserva de cero a muchos suscriptores. `SalesReportService` recibe una estrategia por consulta, de ahí la dependencia discontinua.

## Alcance

Se omiten los miembros de los tipos y las relaciones secundarias, como el acceso directo de `OrdersController` al historial. Las vistas de [Factory Method](03-factory-method.md), [Adapter](04-adapter.md), [Observer](06-observer.md) y [Strategy](07-strategy.md) detallan los canales, sus creadores y los algoritmos de reporte. Los contratos HTTP, la configuración, la carga inicial, el middleware y React quedan fuera del modelo general.
