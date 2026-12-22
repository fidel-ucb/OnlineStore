# OnlineStore — Observer

Comunicar cada venta registrada a los observadores suscritos sin acoplar la fachada a canales concretos.

```mermaid
classDiagram
    direction TB
    class OrderFacade {
        -readonly OrderPublisher _publisher
        +PlaceOrder(string customerEmail, OrderQuantities items) Order
    }
    class OrderPublisher {
        -readonly HashSet~IOrderObserver~ _observers
        +OrderPublisher()
        +Subscribe(IOrderObserver observer) void
        +Unsubscribe(IOrderObserver observer) void
        +Notify(Order order) void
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
    class EmailNotificationCreator {
        +EmailNotificationCreator()
        #CreateChannel() INotificationChannel
    }
    class ConsoleNotificationCreator {
        +ConsoleNotificationCreator()
        #CreateChannel() INotificationChannel
    }
    class Order {
        +int Id
        +string CustomerEmail
        +GetTotal() decimal
    }

    OrderFacade --> "1" OrderPublisher : publica mediante
    OrderFacade ..> Order : procesa y devuelve
    OrderPublisher --> "0..*" IOrderObserver : suscriptores
    OrderPublisher ..> Order : comunica
    IOrderObserver ..> Order : recibe
    IOrderObserver <|.. NotificationCreator
    NotificationCreator ..> Order : lee
    NotificationCreator <|-- EmailNotificationCreator
    NotificationCreator <|-- ConsoleNotificationCreator
```

Alias de tipos usados en las firmas y los campos del diagrama

- `OrderQuantities` equivale a `Dictionary<int, int>`.

## Participantes

| Rol | Tipo |
| --- | --- |
| Desencadena la publicación | `OrderFacade` |
| Subject | `OrderPublisher` |
| Observer | `IOrderObserver` |
| Observador abstracto | `NotificationCreator` |
| ConcreteObserver | `EmailNotificationCreator` |
| ConcreteObserver | `ConsoleNotificationCreator` |
| Información comunicada | `Order` |

## Relaciones y decisiones

La fachada invoca `Notify` después del registro y fuera del bloqueo. El publicador conserva de cero a muchos suscriptores en un `HashSet` con igualdad por referencia. `Subscribe` evita duplicar la misma instancia y `Unsubscribe` la retira. La asociación permite que los observadores existan independientemente del publicador.

`Notify` recorre una copia del conjunto e invoca `Update` en cada observador. Un fallo se trata por separado y los demás reciben la orden. `NotificationCreator` realiza el contrato y sus subclases heredan `Update`. [Factory Method](03-factory-method.md) interviene cuando cada subclase decide qué canal crear.
