# OnlineStore — Builder

Construir un pedido paso a paso y reunir las cantidades de cada producto antes de crear las líneas.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB

    class OrderFacade {
        +PlaceOrder(string customerEmail, OrderQuantities items) OrderResult
    }
    class OrderBuilder {
        +WithCustomer(string email) OrderBuilder
        +AddProduct(Product product, int quantity) OrderBuilder
        +Build(int id) Order
    }
    class Order

    OrderFacade ..> OrderBuilder : crea
    OrderBuilder ..> Order : crea
```

- `OrderQuantities` equivale a `Dictionary<int, int>`.
- `OrderResult` representa la tupla `(Order Order, string? Message)` de la fachada.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `OrderFacade` |
| ConcreteBuilder | `OrderBuilder` |
| Product del patrón | `Order` |

## Relaciones y decisiones

Cada compra utiliza un `OrderBuilder` nuevo. `WithCustomer` y `AddProduct` devuelven la misma instancia para encadenar pasos. El constructor fluido verifica cada cantidad y agrupa por `Product.Id`. Dos copias del mismo producto con cantidades 2 y 3 conservan la primera referencia y producen una línea de 5 unidades.

`Build(int id)` delega en la sobrecarga interna que admite una fecha histórica. `Order` recibe los valores del diccionario, exige al menos un producto y crea sus propias líneas inmutables. Cada línea captura `Price` en `UnitPrice` y referencia un producto. Solo las líneas forman parte de la composición.

La figura sigue a `OrderFacade` como cliente de la compra. `DataSeeder` es el segundo cliente y utiliza la sobrecarga interna para reconstruir pedidos históricos. Ambos controlan la secuencia de pasos. KISS y YAGNI justifican prescindir de un Director y de una interfaz Builder adicional. La [vista general](01-general.md) muestra la composición de la orden y su relación con el catálogo.
