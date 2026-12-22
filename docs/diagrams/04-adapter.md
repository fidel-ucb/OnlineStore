# OnlineStore — Adapter

Permitir que el cliente envíe la confirmación mediante el contrato común de notificaciones.

```mermaid
classDiagram
    direction TB
    class NotificationCreator {
        <<abstract>>
        #NotificationCreator()
        +Update(Order order) void
        #CreateChannel() INotificationChannel*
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
    class ExternalEmailService {
        +ExternalEmailService()
        +SendEmail(string to, string subject, string body) void
    }

    NotificationCreator ..> INotificationChannel : invoca Send
    INotificationChannel <|.. EmailAdapter
    EmailAdapter --> "1" ExternalEmailService : adapta
```

## Participantes

| Rol | Tipo |
| --- | --- |
| Client | `NotificationCreator` |
| Target | `INotificationChannel` |
| Adapter | `EmailAdapter` |
| Adaptee | `ExternalEmailService` |

## Relaciones y decisiones

El cliente utiliza temporalmente el canal que devuelve el método protegido abstracto `CreateChannel()`. `EmailAdapter` realiza la interfaz y mantiene una referencia al servicio recibido en su constructor. La asociación indica navegación hacia un único servicio.

`Send(recipient, message)` invoca `_service.SendEmail(recipient, "Confirmación de compra", message)`. El adaptador aporta el asunto y el servicio simula el envío en consola. Esta variante de objeto utiliza delegación sin heredar del proveedor.
