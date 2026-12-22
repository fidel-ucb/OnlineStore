# OnlineStore — Factory Method

Permitir que cada creador concreto decida qué canal entrega al proceso común de confirmación.

```mermaid
classDiagram
    direction TB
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
    class INotificationChannel {
        <<interface>>
        +Send(string recipient, string message) void
    }
    class EmailAdapter {
        -readonly ExternalEmailService _service
        +EmailAdapter(ExternalEmailService service)
        +Send(string recipient, string message) void
    }
    class ConsoleNotification {
        +ConsoleNotification()
        +Send(string recipient, string message) void
    }
    class ExternalEmailService {
        +ExternalEmailService()
        +SendEmail(string to, string subject, string body) void
    }

    NotificationCreator <|-- EmailNotificationCreator
    NotificationCreator <|-- ConsoleNotificationCreator
    NotificationCreator ..> INotificationChannel : invoca Send
    EmailNotificationCreator ..> EmailAdapter : crea
    EmailNotificationCreator ..> ExternalEmailService : crea
    ConsoleNotificationCreator ..> ConsoleNotification : crea
    INotificationChannel <|.. EmailAdapter
    INotificationChannel <|.. ConsoleNotification
    EmailAdapter --> "1" ExternalEmailService : adapta
```

## Participantes

| Rol | Tipo |
| --- | --- |
| Creator abstracto | `NotificationCreator` |
| ConcreteCreator | `EmailNotificationCreator` |
| ConcreteCreator | `ConsoleNotificationCreator` |
| Product | `INotificationChannel` |
| ConcreteProduct | `EmailAdapter` |
| ConcreteProduct | `ConsoleNotification` |
| Colaborador auxiliar | `ExternalEmailService` |

## Relaciones y decisiones

El método público concreto `Update` prepara el mensaje, obtiene un canal con `CreateChannel()` y llama a `Send(order.CustomerEmail, message)`. El símbolo `#` indica acceso protegido y el sufijo `*` identifica la operación abstracta.

Los dos creadores heredan de `NotificationCreator` y redefinen el método de creación. El de correo crea el servicio y lo inyecta en el adaptador. El de consola crea `ConsoleNotification`. Ambos productos realizan la misma interfaz. El creador abstracto usa el canal como variable local.
