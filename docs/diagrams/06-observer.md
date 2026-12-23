# OnlineStore — Observer

Comunicar cada venta registrada a los observadores suscritos sin acoplar la fachada a canales concretos.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB

    class OrderPublisher {
        +Subscribe(IOrderObserver observer) void
        +Unsubscribe(IOrderObserver observer) void
        +Notify(Order order) string?
    }
    class IOrderObserver {
        <<interface>>
        +Update(Order order) string?
    }
    class NotificationCreator {
        <<abstract>>
        +Update(Order order) string?
    }
    class EmailNotificationCreator
    class InAppNotificationCreator

    OrderPublisher --> "0..*" IOrderObserver
    IOrderObserver <|.. NotificationCreator
    NotificationCreator <|-- EmailNotificationCreator
    NotificationCreator <|-- InAppNotificationCreator
```

## Participantes

| Rol | Tipo |
| --- | --- |
| Subject | `OrderPublisher` |
| Observer | `IOrderObserver` |
| Observador abstracto | `NotificationCreator` |
| ConcreteObserver | `EmailNotificationCreator` |
| ConcreteObserver | `InAppNotificationCreator` |

## Relaciones y decisiones

La fachada invoca `Notify` después del registro y fuera del bloqueo. El publicador conserva de cero a muchos suscriptores en un `HashSet` con igualdad por referencia. `Subscribe` evita duplicar la misma instancia y `Unsubscribe` la retira. La asociación permite que los observadores existan independientemente del publicador.

El retorno opcional de `Update` adapta el patrón clásico para propagar la confirmación InApp al comprador. `Notify` recorre una copia del conjunto e invoca `Update` en cada observador. El publicador conserva el primer mensaje no nulo en una variable local y continúa notificando al resto. Un fallo se trata por separado y la venta sigue registrada. El canal InApp devuelve el texto del comprobante y el correo simulado devuelve `null`. `NotificationCreator` realiza el contrato y sus subclases heredan `Update`. [Factory Method](03-factory-method.md) interviene cuando cada subclase decide qué canal crear.
