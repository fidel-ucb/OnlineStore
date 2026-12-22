# OnlineStore — Builder

Construir un pedido paso a paso y reunir las cantidades de cada producto antes de crear las líneas.

```mermaid
classDiagram
    direction TB
    class OrderFacade {
        +PlaceOrder(string customerEmail, OrderQuantities items) Order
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
        +decimal Price
        +Product(int id, string name, decimal price, int stock)
        ~ValidateQuantity(int quantity) void$
    }

    Order "1" *-- "1..*" OrderItem : crea y contiene
    OrderItem --> "1" Product : referencia
    Order ..> Product : recibe al construir
    OrderFacade ..> OrderBuilder : crea
    OrderFacade ..> Product : obtiene del inventario
    OrderFacade ..> Order : procesa y devuelve
    OrderBuilder --> "0..*" Product : conserva por ID
    OrderBuilder ..> Order : crea
```

El prefijo `~` representa de forma aproximada la visibilidad `internal` de C#, cuyo alcance es el ensamblado.

Alias de tipos usados en las firmas y los campos del diagrama

- `ProductMap` equivale a `Dictionary<int, (Product Product, int Quantity)>`.
- `ProductEntries` equivale a `IReadOnlyCollection<(Product Product, int Quantity)>`.
- `OrderQuantities` equivale a `Dictionary<int, int>`.

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `OrderFacade` |
| Builder concreto | `OrderBuilder` |
| Product del patrón | `Order` |
| Parte del producto construido | `OrderItem` |
| Producto del catálogo | `Product` |

## Relaciones y decisiones

Cada compra utiliza un `OrderBuilder` nuevo. `WithCustomer` y `AddProduct` devuelven la misma instancia para encadenar pasos. El constructor fluido verifica cada cantidad y agrupa por `Product.Id`. Dos copias del mismo producto con cantidades 2 y 3 conservan la primera referencia y producen una línea de 5 unidades.

`Build(int id)` delega en la sobrecarga interna que admite una fecha histórica. `Order` recibe los valores del diccionario, exige al menos un producto y crea sus propias líneas inmutables. Cada línea captura `Price` en `UnitPrice` y referencia un producto. Solo las líneas forman parte de la composición.

La fachada ya dirige la única secuencia de construcción. Por KISS y YAGNI, añadir un Director o una interfaz IBuilder carecería de utilidad en esta variante fluida.
