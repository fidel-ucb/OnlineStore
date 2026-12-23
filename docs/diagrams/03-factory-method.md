# OnlineStore — Factory Method

Permitir que cada creador concreto decida qué canal entrega al proceso común de confirmación.

```mermaid
classDiagram
    direction TB

    class NotificationCreator {
        <<abstract>>
        +Update(Order order) string?
        #CreateChannel() INotificationChannel*
    }
    class EmailNotificationCreator {
        #CreateChannel() INotificationChannel
    }
    class InAppNotificationCreator {
        #CreateChannel() INotificationChannel
    }
    class INotificationChannel {
        <<interface>>
        +Send(string recipient, string message) string?
    }
    class EmailAdapter {
        +Send(string recipient, string message) string?
    }
    class InAppNotification {
        +Send(string recipient, string message) string
    }

    NotificationCreator <|-- EmailNotificationCreator
    NotificationCreator <|-- InAppNotificationCreator
    NotificationCreator ..> INotificationChannel
    EmailNotificationCreator ..> EmailAdapter : crea
    InAppNotificationCreator ..> InAppNotification : crea
    EmailAdapter ..|> INotificationChannel
    InAppNotification ..|> INotificationChannel
```

## Participantes

| Rol | Tipo |
| --- | --- |
| Creator abstracto | `NotificationCreator` |
| ConcreteCreator | `EmailNotificationCreator` |
| ConcreteCreator | `InAppNotificationCreator` |
| Product | `INotificationChannel` |
| ConcreteProduct | `EmailAdapter` |
| ConcreteProduct | `InAppNotification` |

## Relaciones y decisiones

El método público concreto `Update` prepara el mensaje, obtiene un canal con `CreateChannel()` y llama a `Send(order.CustomerEmail, message)`. El símbolo `#` indica acceso protegido y el sufijo `*` identifica la operación abstracta.

Los dos creadores heredan de `NotificationCreator` y redefinen el método de creación. El de correo crea el servicio y lo inyecta en el adaptador. El de InApp crea `InAppNotification`. Ambos productos realizan la misma interfaz. `Update` devuelve el resultado de `Send`. InApp proporciona el texto para el comprobante y el adaptador de correo devuelve `null` tras simular el envío.
