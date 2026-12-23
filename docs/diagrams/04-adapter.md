# OnlineStore — Adapter

Permitir que el cliente envíe la confirmación mediante el contrato común de notificaciones.

```mermaid
classDiagram
    direction TB

    class NotificationCreator {
        <<abstract>>
        +Update(Order order) string?
    }
    class INotificationChannel {
        <<interface>>
        +Send(string recipient, string message) string?
    }
    class EmailAdapter {
        +Send(string recipient, string message) string?
    }
    class ExternalEmailService {
        +SendEmail(string to, string subject, string body) void
    }

    NotificationCreator ..> INotificationChannel
    INotificationChannel <|.. EmailAdapter
    EmailAdapter --> "1" ExternalEmailService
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

`Send(recipient, message)` invoca `_service.SendEmail(recipient, "Confirmación de compra", message)`. El adaptador aporta el asunto y el servicio simula el envío en consola. El adaptador devuelve `null` porque este canal no aporta texto al comprobante. La delegación evita heredar del proveedor.
