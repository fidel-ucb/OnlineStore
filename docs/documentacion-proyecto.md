# OnlineStore — Diseño orientado a objetos y patrones de diseño

## Índice

1. [Introducción](#apartado-1)
2. [Objetivos](#apartado-2)
3. [Alcance y requisitos funcionales](#apartado-3)
4. [Tecnologías utilizadas](#apartado-4)
5. [Diseño general del sistema](#apartado-5)
6. [Modelo de dominio](#apartado-6)
7. [Patrones de diseño creacionales](#apartado-7)
8. [Patrones de diseño estructurales](#apartado-8)
9. [Patrones de diseño de comportamiento](#apartado-9)
10. [Aplicación de los principios SOLID](#apartado-10)
11. [Aplicación de KISS, DRY y YAGNI](#apartado-11)
12. [Integración y colaboración entre patrones](#apartado-12)
13. [Decisiones de diseño y adaptaciones de los patrones](#apartado-13)
14. [Ejemplo de funcionamiento](#apartado-14)
15. [Conclusiones](#apartado-15)
16. [Referencias](#apartado-16)

<a id="apartado-1"></a>

## 1. Introducción

Una compra en OnlineStore modifica dos registros que deben mantenerse coherentes. Las unidades vendidas salen del inventario y su importe pasa a formar parte del historial. Si falta un artículo, el resto del pedido debe conservar sus existencias. Si falla un aviso después del registro, la venta sigue siendo válida. Esta diferencia determina dónde se valida la compra y cuándo se comunican sus resultados.

El proyecto de la asignatura *Design Principles and Patterns* de la Maestría en Ingeniería de Software Avanzada aborda ese flujo mediante objetos de dominio, servicios de aplicación y una API REST. Se examinan seis patrones de diseño según la responsabilidad que distribuyen y las decisiones que permiten modificar de forma independiente (Gamma et al., 1994).

<a id="apartado-2"></a>

## 2. Objetivos

### 2.1. Objetivo general

Desarrollar una aplicación orientada a objetos para gestionar pedidos de una tienda en línea mediante patrones de diseño que separen la construcción de órdenes, el control de existencias, la comunicación con el comprador y el análisis de ventas.

### 2.2. Objetivos específicos

- Modelar los productos, pedidos y líneas de compra con sus respectivas reglas de negocio.
- Implementar Builder y Factory Method para construir pedidos y crear canales de notificación.
- Aplicar Adapter y Facade para integrar el servicio de correo y coordinar las compras.
- Implementar Observer y Strategy para comunicar ventas y calcular reportes.
- Aplicar SOLID, KISS, DRY y YAGNI al delimitar responsabilidades, contratos y dependencias.
- Representar el modelo y sus seis patrones mediante diagramas de clases UML.
- Exponer las operaciones de inventario, pedidos y reportes mediante una API REST.

<a id="apartado-3"></a>

## 3. Alcance y requisitos funcionales

### 3.1. Trazabilidad funcional

| Identificador | Requisito funcional | Descripción | Clases responsables |
| --- | --- | --- | --- |
| RF-01 | Registro de productos | Validar los datos y rechazar un identificador repetido. | `ProductsController`, `Product`, `InMemoryInventory` |
| RF-02 | Consulta de productos | Obtener el catálogo o una copia del producto indicado por ID. | `ProductsController`, `InMemoryInventory` |
| RF-03 | Consulta de existencias | Consultar el valor de `Stock` incluido en cada producto. | `ProductsController`, `InMemoryInventory`, `Product` |
| RF-04 | Reposición de existencias | Incrementar el saldo en una cantidad positiva y devolver el producto actualizado. | `ProductsController`, `InMemoryInventory`, `Product` |
| RF-05 | Procesamiento de órdenes de compra | Validar cantidades, consolidar líneas, asignar un ID y registrar la orden. | `OrdersController`, `OrderFacade`, `OrderBuilder`, `Order`, `InMemorySalesRegister` |
| RF-06 | Descuento de existencias | Comprobar la disponibilidad de todas las líneas antes de descontar unidades. | `OrderFacade`, `InMemoryInventory`, `Product` |
| RF-07 | Notificaciones de compra | Mostrar la confirmación InApp en el comprobante y simular el correo. | `OrderPublisher`, `NotificationCreator`, `EmailNotificationCreator`, `InAppNotificationCreator`, `EmailAdapter`, `ExternalEmailService`, `InAppNotification`, `OrdersController` |
| RF-08 | Consulta del historial de pedidos | Recuperar órdenes con fecha, comprador, líneas e importes. | `OrdersController`, `InMemorySalesRegister`, `Order`, `OrderItem` |
| RF-09 | Reportes de ventas por producto | Sumar subtotales por identificador y nombre. | `ReportsController`, `SalesReportService`, `SalesByProductStrategy` |
| RF-10 | Reportes de ventas por día | Sumar totales por fecha local de la orden. | `ReportsController`, `SalesReportService`, `SalesByDayStrategy` |

### 3.2. Límites del ejercicio

Los productos y las ventas se conservan en memoria durante la ejecución. Al reiniciar el servidor se reconstruye el estado inicial desde dos archivos JSON. Se pierden las operaciones posteriores a la carga porque no existe una base de datos ni se reescriben los archivos. El correo se simula en consola. La notificación InApp se limita al comprobante inmediato de la compra y no se almacena en el historial. El comprador se identifica mediante una dirección de correo, sin autenticación ni procesamiento de pagos reales.

La actividad evalúa la distribución de responsabilidades y el comportamiento de los objetos. Conforme a YAGNI, se excluyen la gestión de cuentas, la persistencia duradera y las integraciones externas, que exigirían requisitos adicionales de identidad, recuperación y conciliación.

<a id="apartado-4"></a>

## 4. Tecnologías utilizadas

El [proyecto web](../backend/OnlineStore.Api/OnlineStore.Api.csproj) y la [configuración del SDK](../backend/global.json) definen la plataforma del backend. Las versiones de React y Vite corresponden a las [dependencias resueltas](../frontend/package-lock.json) a partir del [manifiesto del frontend](../frontend/package.json).

| Tecnología | Versión o configuración | Propósito |
| --- | --- | --- |
| C# | Predeterminada para `net10.0` | Implementar el dominio, los servicios y los contratos. |
| .NET | 10.0, SDK base 10.0.100 con `latestFeature` | Compilar y ejecutar el backend. |
| ASP.NET Core Web API | 10, SDK Web | Atender solicitudes HTTP. |
| Controllers | ASP.NET Core 10 | Vincular rutas, parámetros y respuestas a acciones. |
| Inyección de dependencias nativa | .NET 10 | Resolver colaboradores y administrar su ciclo de vida. |
| System.Text.Json | .NET 10 | Procesar JSON en la API y durante la carga inicial. |
| React y React DOM | 19.3.1 | Presentar las vistas y gestionar el estado de la interfaz. |
| JavaScript | Módulos ES y JSX | Gestionar eventos y solicitudes mediante Fetch. |
| Vite | 8.4.5 | Servir y compilar la aplicación web. |
| CSS | — | Definir estilos y adaptación a pantallas pequeñas. |
| Git | — | Mantener el historial del proyecto. |
| Mermaid | — | Representar clases y relaciones en Markdown. |

<a id="apartado-5"></a>

## 5. Diseño general del sistema

### 5.1. Comunicación y organización

El frontend React permite consultar productos, preparar una compra y recuperar pedidos y reportes. El [cliente HTTP](../frontend/src/services/api.js) intercambia JSON con ASP.NET Core. Al confirmar la compra se transmiten el correo, los identificadores y las cantidades. El servidor obtiene los precios del inventario y devuelve los importes definitivos. El comprobante presenta estos valores aunque el navegador haya calculado previamente una estimación.

El backend se organiza en un único proyecto [OnlineStore.Api](../backend/OnlineStore.Api/). Las carpetas agrupan responsabilidades dentro del mismo proceso.

| Directorio | Responsabilidad |
| --- | --- |
| `Controllers` | Interpretar solicitudes de productos, pedidos y reportes y construir las respuestas HTTP. |
| `Contracts` | Definir los datos de entrada mediante `ProductRequest`, `RestockRequest`, `OrderRequest` y `OrderItemRequest`. |
| `Domain` | Proteger las reglas de los productos, las órdenes y sus líneas. |
| `Abstractions` | Establecer los contratos de inventario y registro de ventas. |
| `Data` | Implementar ambos contratos en memoria y reconstruir los datos iniciales. |
| `Orders` | Construir órdenes y coordinar el procesamiento de una compra. |
| `Notifications` | Administrar suscripciones, devolver la confirmación InApp y adaptar el correo simulado. |
| `Reports` | Proporcionar las ventas a los algoritmos de agrupación. |
| `Configuration` | Registrar servicios, configurar JSON y CORS e iniciar las suscripciones y la carga. |
| `Middleware` | Traducir excepciones a códigos HTTP y mensajes JSON. |

### 5.2. Arranque y tratamiento de errores

[Program.cs](../backend/OnlineStore.Api/Program.cs) actúa como punto de composición. Delega en `ServiceRegistration` la configuración de los controladores, los servicios y el origen permitido para el frontend. Una vez construida la aplicación, se habilitan CORS y `ExceptionMiddleware`. `ConfigureObservers` suscribe a los dos creadores de notificaciones y `SeedData` ejecuta `DataSeeder` antes de atender las rutas.

Primero se registran los productos de [products.json](../backend/OnlineStore.Api/Data/products.json). Luego se reconstruyen las órdenes de [orders.json](../backend/OnlineStore.Api/Data/orders.json) a partir de la antigüedad, la hora local y los precios del catálogo. Si la hora calculada supera la del arranque, se utiliza esta última. Cada orden descuenta unidades y se registra una vez.

Los errores de argumentos o desbordamiento producen una respuesta 400. Un producto inexistente genera 404 y un conflicto de existencias o de identificadores genera 409. Ante un error inesperado se devuelve 500 con un mensaje general. La validación automática de los controladores también utiliza el campo `message`.

### 5.3. Vista general

El modelo sigue las convenciones de clases y relaciones tratadas en la asignatura (Kawaida Villegas, s. f.-a, s. f.-b). La [figura 1](#figura-1) reúne 16 tipos de siete espacios de nombres y 17 relaciones. Permite seguir las compras desde los controladores y distinguir los contratos de almacenamiento de sus implementaciones. Las siete figuras son vistas selectivas. La general omite los miembros de las clases y las relaciones secundarias. Las demás detallan los participantes y las operaciones de cada patrón, incluidos los creadores de canales y las estrategias concretas. Los contratos HTTP, el arranque, la configuración, la carga inicial, el middleware y React quedan fuera de estas vistas.

<a id="figura-1"></a>

**[Figura 1. Diagrama general de clases del sistema.](diagrams/01-general.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

En las figuras de los patrones, `+` indica una operación pública y `#` una protegida. El sufijo `*` identifica el método abstracto de creación. La tabla recoge los alias que abrevian las firmas de las figuras 2, 5 y 7.

| Alias de las figuras | Tipo de C# |
| --- | --- |
| `OrderQuantities` | `Dictionary<int, int>` |
| `OrderResult` | `(Order Order, string? Message)` |
| `ReportData` | `Dictionary<string, decimal>` |

<a id="apartado-6"></a>

## 6. Modelo de dominio

### 6.1. Product

`Product` reúne `Id`, `Name`, `Price` y `Stock`. El constructor exige un identificador positivo y un nombre con contenido, recorta los espacios exteriores y rechaza precios o existencias negativos. Solo la propia clase puede asignar `Stock`. `IncreaseStock` acepta cantidades positivas y comprueba el desbordamiento. `DecreaseStock` llama a `EnsureStock`, que utiliza `HasStock` para impedir que el saldo quede por debajo de cero.

`InMemoryInventory` mantiene las instancias que representan las existencias. Al registrar y consultar se utiliza `Snapshot`. Modificar las existencias de una copia no altera el saldo almacenado. Dos consultas del mismo ID pueden devolver objetos distintos, aspecto que condiciona la construcción descrita en la [figura 2](#figura-2).

### 6.2. Order

El constructor interno de `Order` exige un `Id` positivo, un `CustomerEmail` válido y al menos un producto. `Date` toma la fecha proporcionada o la hora local actual. La orden crea un `OrderItem` por entrada y expone `Items` como `IReadOnlyList<OrderItem>` mediante `AsReadOnly()`. `GetTotal()` suma los subtotales y se evalúa durante la construcción para detectar un posible desbordamiento antes de descontar existencias.

### 6.3. OrderItem e identidad de las líneas

Cada línea requiere un `Product` y una `Quantity` positiva. Al construirse copia `Product.Price` en `UnitPrice`. Las tres propiedades son de solo lectura. `GetSubtotal()` multiplica la cantidad por el precio capturado, de modo que el historial se calcula sin volver a consultar el catálogo. La referencia al producto permite leer su nombre y su identificador.

En la [figura 1](#figura-1), `Order "1" *-- "1..*" OrderItem` expresa que cada orden contiene una o más líneas propias. La asociación `OrderItem --> "1" Product` permite navegar desde cada línea hacia un producto. El producto tiene identidad en el catálogo y puede aparecer en distintas órdenes.

La composición describe la pertenencia de las líneas. La decisión de identificarlas responde a otro criterio. Como `OrderBuilder` consolida por `Product.Id` y ninguna operación requiere buscar o actualizar una línea de manera independiente, basta distinguir el producto dentro del pedido. La composición UML es compatible con una identidad propia para cada línea.

<a id="apartado-7"></a>

## 7. Patrones de diseño creacionales

### 7.1. Builder

**Definición.** Builder separa los pasos de construcción de un objeto de su representación final (Kawaida Villegas, s. f.-c). En OnlineStore, el objeto en preparación puede recibir nuevas cantidades, mientras que una orden terminada expone líneas de solo lectura.

**Problema y justificación.** Tanto una compra como la reconstrucción histórica requieren reunir el comprador y los artículos antes de crear la orden. Si se usara cada instancia devuelta por el inventario como clave, dos copias del mismo producto podrían formar líneas distintas. Un constructor fluido permite consolidar esos datos sin exponer una orden incompleta.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Client (aplicación) | `OrderFacade`, `DataSeeder` | Preparan una compra actual o reconstruyen un pedido histórico, respectivamente. |
| ConcreteBuilder | `OrderBuilder` | Acumula el correo y las cantidades por identificador. |
| Product | `Order` | Representa el pedido construido y crea sus líneas. |

La [figura 2](#figura-2) sigue la compra iniciada por `OrderFacade`. El segundo cliente, `DataSeeder`, utiliza el mismo Builder durante la carga inicial. En el dominio, `Product` representa el artículo del catálogo y aporta su identificador y precio. Al construirse, `Order` crea un `OrderItem` por cada entrada consolidada. Cada línea conserva la cantidad y el precio unitario de la compra.

<a id="figura-2"></a>

**[Figura 2. Aplicación del patrón Builder.](diagrams/02-builder.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** `WithCustomer` y `AddProduct` devuelven la misma instancia, lo que permite encadenar operaciones. El diccionario conserva la primera referencia asociada al ID. Si se añaden dos unidades con una copia del producto 1 y tres con otra, se obtiene una sola línea de cinco unidades. La suma se realiza en contexto `checked`.

Archivo [`backend/OnlineStore.Api/Orders/OrderBuilder.cs`](../backend/OnlineStore.Api/Orders/OrderBuilder.cs)

```csharp
    public OrderBuilder AddProduct(Product product, int quantity)
    {
        Product.ValidateQuantity(quantity);
        _products[product.Id] = _products.TryGetValue(product.Id, out var existing)
            ? (existing.Product, checked(existing.Quantity + quantity))
            : (product, quantity);
        return this;
    }

    public Order Build(int id) => Build(id, null);

    internal Order Build(int id, DateTime? date) => new(id, _customerEmail, _products.Values, date);
```

`Build(int id)` delega en la sobrecarga interna. La fachada deja que `Order` asigne la fecha actual y `DataSeeder` proporciona la fecha histórica. En ambos casos se entregan los valores del diccionario a `Order`, que calcula el total antes del descuento de existencias.

**Beneficios y límites.** La misma validación sirve para ambos orígenes. La variante Fluent Builder concentra los pasos en una sola clase y los clientes controlan su secuencia. KISS y YAGNI justifican prescindir de un Director independiente y de una interfaz Builder mientras exista una única representación. El estado se conserva tras `Build`, por lo que se crea una instancia nueva para cada pedido.

### 7.2. Factory Method

**Definición.** Factory Method permite que una operación de la clase base utilice un producto cuya clase concreta determina una subclase mediante un método de creación.

**Problema y justificación.** Los dos avisos tienen el mismo destinatario y mensaje, pero requieren objetos distintos. Separar la creación permite conservar una sola implementación de la confirmación y delegar en cada creador los argumentos que necesita su canal.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Creator | `NotificationCreator` | Define la operación común y declara el método de creación. |
| ConcreteCreator | `EmailNotificationCreator` | Crea el adaptador con el servicio de correo. |
| ConcreteCreator | `InAppNotificationCreator` | Crea el canal InApp. |
| Product | `INotificationChannel` | Define el envío y el retorno opcional de un aviso para la aplicación. |
| ConcreteProduct | `EmailAdapter` | Traduce la llamada para el servicio de correo. |
| ConcreteProduct | `InAppNotification` | Devuelve la confirmación para el comprobante del comprador. |

<a id="figura-3"></a>

**[Figura 3. Aplicación del patrón Factory Method.](diagrams/03-factory-method.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** `Update` es concreto. Prepara el texto y llama al método protegido abstracto `CreateChannel()`. El despacho polimórfico selecciona la redefinición correspondiente al observador que recibe la orden. `Update` devuelve el resultado de `Send`. El canal InApp proporciona el texto preparado para ese pedido. El canal de correo delega el envío simulado y devuelve `null`.

Archivo [`backend/OnlineStore.Api/Notifications/NotificationCreator.cs`](../backend/OnlineStore.Api/Notifications/NotificationCreator.cs)

```csharp
    public string? Update(Order order)
    {
        var message = $"Su pedido número {order.Id} ha sido registrado correctamente.";
        var channel = CreateChannel();
        return channel.Send(order.CustomerEmail, message);
    }

    protected abstract INotificationChannel CreateChannel();
```

Archivo [`backend/OnlineStore.Api/Notifications/EmailNotificationCreator.cs`](../backend/OnlineStore.Api/Notifications/EmailNotificationCreator.cs)

```csharp
    protected override INotificationChannel CreateChannel() => new EmailAdapter(new ExternalEmailService());
```

Archivo [`backend/OnlineStore.Api/Notifications/InAppNotification.cs`](../backend/OnlineStore.Api/Notifications/InAppNotification.cs)

```csharp
    public string Send(string recipient, string message) => message;
```

**Beneficios y límites.** Una fábrica simple basada en condicionales concentraría la elección en una función que examina el tipo de canal. Aquí se selecciona al creador al suscribirlo y su redefinición decide qué construir. Se evita modificar `Update` para cada variante, a cambio de mantener una subclase por forma de creación e instanciar el canal en cada aviso.

<a id="apartado-8"></a>

## 8. Patrones de diseño estructurales

### 8.1. Adapter

**Definición.** Adapter permite utilizar un objeto a través de la interfaz esperada por su cliente mediante la traducción de operaciones y argumentos (Kawaida Villegas, s. f.-d).

**Problema y justificación.** El cliente utiliza `Send(recipient, message)`. El servicio de correo necesita `SendEmail(to, subject, body)`. Incorporar el asunto al contrato compartido obligaría a los canales sin asunto a recibir un dato que solo interesa al correo.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Client | `NotificationCreator` | Invoca `Send` desde `Update`. |
| Target | `INotificationChannel` | Define destinatario y mensaje. |
| Adapter | `EmailAdapter` | Completa y delega la llamada de correo. |
| Adaptee | `ExternalEmailService` | Recibe destinatario, asunto y cuerpo y simula el envío. |

<a id="figura-4"></a>

**[Figura 4. Aplicación del patrón Adapter.](diagrams/04-adapter.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** `EmailNotificationCreator` entrega una instancia de `ExternalEmailService` al constructor del adaptador. `EmailAdapter` conserva la referencia en `_service`, asigna `recipient` a `to` y `message` a `body` e incorpora el asunto fijo. El retorno `null` indica que el canal no aporta un mensaje a la interfaz. El resultado de `Send` no acredita la entrega de correo.

Archivo [`backend/OnlineStore.Api/Notifications/EmailAdapter.cs`](../backend/OnlineStore.Api/Notifications/EmailAdapter.cs)

```csharp
    public string? Send(string recipient, string message)
    {
        _service.SendEmail(recipient, "Confirmación de compra", message);
        return null;
    }
```

**Beneficios y límites.** La variante Object Adapter utiliza composición de objetos como técnica de programación, mediante una referencia y delegación. La figura muestra una asociación navegable a un servicio recibido por constructor. Una composición UML con rombo negro implicaría propiedad exclusiva de una parte, condición que el adaptador no exige. El asunto queda centralizado, aunque cambiarlo requiere modificar el adaptador. El servicio simula el envío en consola.

### 8.2. Facade

**Definición.** Facade ofrece al cliente una operación de acceso a un conjunto de colaboradores que deben intervenir en un orden determinado.

**Problema y justificación.** Una orden válida puede superar las existencias disponibles. Además, comunicar una venta antes de registrarla produciría confirmaciones incorrectas. `PlaceOrder` reúne la secuencia de compra en un solo punto y permite al controlador ocuparse del intercambio HTTP.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Client (aplicación) | `OrdersController` | Valida y agrupa las cantidades, invoca la fachada y prepara la respuesta HTTP. |
| Facade | `OrderFacade` | Coordina la compra y delimita el bloqueo compartido. |
| Clases del subsistema | `InMemoryInventory`, `InMemorySalesRegister`, `OrderBuilder`, `OrderPublisher` | Gestionan las existencias, registran la venta, construyen la orden y notifican a los suscriptores, respectivamente. |

La fachada accede a las dos primeras clases mediante los contratos `IInventory` e `ISalesRegister`. Recibe ambos servicios y el publicador por constructor. Crea un `OrderBuilder` para cada compra. La figura 5 se limita al procesamiento de una compra. La figura 1 identifica las implementaciones de ambos contratos.

<a id="figura-5"></a>

**[Figura 5. Aplicación del patrón Facade.](diagrams/05-facade.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** El controlador verifica cada cantidad antes de sumarla por ID. La fachada obtiene los productos dentro de `_purchaseLock` y los incorpora a un Builder local. Se evalúa `GetNextId()` antes de invocar `Build`. La orden resultante se utiliza para descontar las existencias y registrar la venta. Después de liberar el bloqueo se publica la orden y se devuelve una tupla con el pedido y el aviso opcional. Esta tupla permite transportar ambos valores sin modificar `Order` ni almacenar el mensaje en los servicios compartidos.

Archivo [`backend/OnlineStore.Api/Orders/OrderFacade.cs`](../backend/OnlineStore.Api/Orders/OrderFacade.cs)

```csharp
        lock (_purchaseLock)
        {
            var builder = new OrderBuilder().WithCustomer(customerEmail);
            foreach (var (id, quantity) in items)
                builder.AddProduct(_inventory.GetProduct(id), quantity);

            order = builder.Build(_salesRegister.GetNextId());
            _inventory.DeductStock(order.Items);
            _salesRegister.Register(order);
        }

        return (order, _publisher.Notify(order));
```

`OrdersController` incorpora el aviso en `message` al construir la respuesta HTTP 201. Si el valor es `null`, la configuración JSON omite el campo. [NewOrderPage.jsx](../frontend/src/pages/NewOrderPage.jsx) presenta `receipt.message` o, en su ausencia, el identificador del pedido. El comprobante conserva los importes y la dirección de correo en ambos casos.

Archivo [`backend/OnlineStore.Api/Controllers/OrdersController.cs`](../backend/OnlineStore.Api/Controllers/OrdersController.cs)

```csharp
        var (order, message) = facade.PlaceOrder(request.CustomerEmail, quantities);
        return StatusCode(StatusCodes.Status201Created, OrderResponse(order, message));
```

**Beneficios y límites.** El bloqueo de la fachada serializa las compras. El inventario comprueba todas las cantidades antes del primer descuento y el registro controla la unicidad del identificador. La fachada coordina estas operaciones y deja los cálculos y las reglas de negocio en sus respectivos objetos. Esta distribución evita concentrar las responsabilidades en un *God Object* (Kawaida Villegas, s. f.-e). Para consultar el historial, `OrdersController` accede directamente a `ISalesRegister`.

<a id="apartado-9"></a>

## 9. Patrones de diseño de comportamiento

### 9.1. Observer

**Definición.** Observer establece una relación de uno a muchos en la que el sujeto comunica un acontecimiento a los objetos suscritos (Kawaida Villegas, s. f.-f).

**Problema y justificación.** Una venta origina dos avisos independientes. Si la fachada llamara directamente a cada canal, tendría que conocer todos los canales y gestionar sus fallos. El publicador mantiene esa lista y aísla los errores de cada suscriptor.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Subject / ConcreteSubject | `OrderPublisher` | Gestiona las suscripciones y comunica la orden registrada a los observadores. |
| Observer | `IOrderObserver` | Define la recepción mediante `Update`. |
| ConcreteObserver | `EmailNotificationCreator` | Hereda `Update` y selecciona el canal de correo. |
| ConcreteObserver | `InAppNotificationCreator` | Hereda `Update` y selecciona el canal InApp. |

`OrderPublisher` reúne en una sola clase la gestión de suscripciones y la publicación. La orden se transmite como argumento de `Update`. La clase abstracta `NotificationCreator` implementa `IOrderObserver` y comparte la preparación del mensaje entre los dos observadores concretos. Esta clase base también cumple el rol de *Creator* en Factory Method.

<a id="figura-6"></a>

**[Figura 6. Aplicación del patrón Observer.](diagrams/06-observer.md)**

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

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** Durante el arranque, `ConfigureObservers` crea y suscribe las dos instancias. `Subscribe` incorpora un observador y `Unsubscribe` lo retira. El `HashSet` usa igualdad por referencia. Suscribir dos veces el mismo objeto conserva una entrada, mientras que dos instancias de la misma clase son suscripciones distintas.

Archivo [`backend/OnlineStore.Api/Notifications/OrderPublisher.cs`](../backend/OnlineStore.Api/Notifications/OrderPublisher.cs)

```csharp
    public string? Notify(Order order)
    {
        string? message = null;
        foreach (var observer in _observers.ToArray())
        {
            try
            {
                var result = observer.Update(order);
                message ??= result;
            }
            catch (Exception)
            {
                // La venta ya está registrada y los demás canales deben recibirla.
                Console.Error.WriteLine($"Falló la notificación de {observer.GetType().Name} para el pedido {order.Id}.");
            }
        }

        return message;
    }
```

`Notify` recorre una copia del conjunto e invoca `Update(order)` dentro de un bloque de manejo de excepciones por observador. El retorno opcional de `Update` adapta el patrón Observer clásico para propagar la confirmación InApp. `Notify` conserva el primer resultado no nulo en una variable local y ejecuta todos los observadores. Así, cada solicitud recibe su propio mensaje sin depender del orden de los dos canales. Si una llamada falla, se informa en la salida de error y se continúa con las demás. `DataSeeder` registra los pedidos históricos directamente, sin invocar `OrderFacade.PlaceOrder` ni `Notify`. Por eso la carga no emite avisos aunque los observadores ya estén suscritos.

**Beneficios y límites.** La fachada desconoce los canales concretos y un fallo de notificación deja intacta la venta registrada. La ejecución es síncrona, por lo que un observador lento puede demorar la respuesta. No se implementan reintentos ni confirmaciones de entrega.

### 9.2. Strategy

**Definición.** Strategy encapsula algoritmos intercambiables detrás de una operación común. El contexto proporciona los datos y delega el cálculo.

**Problema y justificación.** Los dos reportes parten del historial, pero operan con unidades distintas. El reporte por producto recorre líneas y el diario utiliza órdenes completas. Un contrato compartido permite variar la agrupación manteniendo un único acceso al registro.

| Rol GoF o función en la aplicación | Clase o interfaz | Responsabilidad en OnlineStore |
| --- | --- | --- |
| Client (aplicación) | `ReportsController` | Selecciona e instancia el algoritmo según la ruta. |
| Context | `SalesReportService` | Obtiene las ventas y las entrega a la estrategia. |
| Strategy | `ISalesReportStrategy` | Define `Generate` sobre una lista de órdenes de solo lectura. |
| ConcreteStrategy | `SalesByProductStrategy` | Agrupa las líneas por ID y nombre y suma subtotales. |
| ConcreteStrategy | `SalesByDayStrategy` | Agrupa las órdenes por fecha local y suma totales. |

<a id="figura-7"></a>

**[Figura 7. Aplicación del patrón Strategy.](diagrams/07-strategy.md)**

```mermaid
classDiagram
    direction TB

    class ReportsController {
        +GetSalesByProduct() IActionResult
        +GetSalesByDay() IActionResult
    }
    class SalesByProductStrategy {
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class SalesReportService {
        +Generate(ISalesReportStrategy strategy) ReportData
    }
    class SalesByDayStrategy {
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }
    class ISalesReportStrategy {
        <<interface>>
        +Generate(IReadOnlyList~Order~ orders) ReportData
    }

    ReportsController ..> SalesByProductStrategy : crea
    ReportsController --> "1" SalesReportService
    ReportsController ..> SalesByDayStrategy : crea
    SalesByProductStrategy ..|> ISalesReportStrategy
    SalesReportService ..> ISalesReportStrategy
    SalesByDayStrategy ..|> ISalesReportStrategy
```

Fuente: Elaboración propia a partir del código de OnlineStore.

**Funcionamiento.** `GET /api/reports/by-product` selecciona `SalesByProductStrategy` y `GET /api/reports/by-day` selecciona `SalesByDayStrategy`. El servicio recibe la instancia elegida en cada invocación.

Archivo [`backend/OnlineStore.Api/Reports/SalesReportService.cs`](../backend/OnlineStore.Api/Reports/SalesReportService.cs)

```csharp
    public Dictionary<string, decimal> Generate(ISalesReportStrategy strategy) =>
        strategy.Generate(_salesRegister.GetOrders());
```

La estrategia por producto emplea `SelectMany` de LINQ para recorrer las líneas, `GroupBy` para formar los grupos y `ToDictionary` para materializar los resultados. La estrategia diaria utiliza como clave la fecha en formato `yyyy-MM-dd` y suma `GetTotal()`. Ambas producen un diccionario de claves textuales e importes decimales.

Archivo [`backend/OnlineStore.Api/Reports/SalesByProductStrategy.cs`](../backend/OnlineStore.Api/Reports/SalesByProductStrategy.cs)

```csharp
    public Dictionary<string, decimal> Generate(IReadOnlyList<Order> orders) =>
        orders.SelectMany(order => order.Items)
            .GroupBy(item => $"{item.Product.Id} - {item.Product.Name}")
            .ToDictionary(group => group.Key, group => group.Sum(item => item.GetSubtotal()));
```

**Beneficios y límites.** El servicio compartido conserva `ISalesRegister` por constructor, como indica la asociación de la [figura 1](#figura-1). La [figura 7](#figura-7) destaca la dependencia discontinua hacia `ISalesReportStrategy`, que solo interviene durante `Generate`. Guardar una estrategia mutable en el servicio permitiría que otra solicitud cambiase el algoritmo entre su selección y su uso. Pasarla como argumento evita ese estado compartido. El controlador mantiene la responsabilidad de seleccionar las clases concretas.

<a id="apartado-10"></a>

## 10. Aplicación de los principios SOLID

### 10.1. Single Responsibility Principle

El principio de responsabilidad única propone reunir las decisiones que cambian por una misma razón (Kawaida Villegas, s. f.-b). Una modificación en la política de existencias afecta a `Product`, mientras que la fórmula del importe de una línea reside en `OrderItem`. La secuencia de compra corresponde a `OrderFacade` y el intercambio HTTP del catálogo a `ProductsController`.

`DataSeeder` interpreta los datos iniciales, `ExceptionMiddleware` establece cómo se comunican errores y `ServiceRegistration` concentra la configuración de la aplicación.

### 10.2. Open/Closed Principle

El principio abierto/cerrado favorece la extensión de un comportamiento sin modificar su parte estable. Por ejemplo, un reporte mensual podría implementar `ISalesReportStrategy` y reutilizar `SalesReportService.Generate`. La selección de la nueva estrategia requeriría una acción en `ReportsController`.

Para incorporar otro canal se podría implementar `INotificationChannel`, definir una subclase de `NotificationCreator` y suscribirla en `ConfigureObservers`. `OrderFacade` y `OrderPublisher` conservarían su comportamiento.

### 10.3. Liskov Substitution Principle

La sustitución exige preservar las condiciones y resultados en que se apoya el cliente. `NotificationCreator` debe poder pasar el mismo destinatario y texto a cualquier `INotificationChannel` sin aportar parámetros propios de un proveedor. El contrato admite un texto de retorno opcional. `EmailAdapter` aporta el asunto y devuelve `null` después de simular el envío. `InAppNotification` devuelve el aviso que React presenta al comprador. Una exigencia adicional de credenciales al llamador rompería ese uso.

Cada implementación de `ISalesReportStrategy` debe aceptar el historial proporcionado, mantenerlo intacto y devolver importes agrupados, también con una lista vacía. Para los dos reportes definidos, cada importe se contabiliza una vez. Por ello, la suma de los grupos debe coincidir con el total del mismo historial. Una implementación que omitiera líneas o duplicara ventas incumpliría esa expectativa aun con una firma idéntica.

### 10.4. Interface Segregation Principle

El principio de segregación busca que cada cliente dependa de las operaciones necesarias para su tarea. `IOrderObserver.Update` recibe una orden, `INotificationChannel.Send` recibe un destinatario y un mensaje, e `ISalesReportStrategy.Generate` procesa ventas. Esta separación permite desarrollar un canal sin conocer la administración de suscripciones.

Los contratos de almacenamiento son más amplios. `OrderFacade` utiliza `GetProduct` y `DeductStock` de `IInventory`, mientras que `ProductsController` necesita además altas, listado y reposición. `SalesReportService` solo consulta `GetOrders` de `ISalesRegister`. Estos consumidores dependen, por tanto, de algunas operaciones que no utilizan.

### 10.5. Dependency Inversion Principle

La inversión de dependencias orienta el código de coordinación hacia contratos que expresan operaciones del negocio. En la [figura 1](#figura-1), `OrderFacade` conserva asociaciones hacia `IInventory` e `ISalesRegister`. Las flechas de realización parten de `InMemoryInventory` e `InMemorySalesRegister` hacia sus interfaces. La fachada puede solicitar un descuento y registrar una venta sin manipular las listas internas.

La inyección de dependencias es el mecanismo utilizado para proporcionar los objetos. El constructor de `OrderFacade` recibe ambos contratos y `OrderPublisher`. El contenedor resuelve las implementaciones según el registro de `ServiceRegistration`.

Archivo [`backend/OnlineStore.Api/Configuration/ServiceRegistration.cs`](../backend/OnlineStore.Api/Configuration/ServiceRegistration.cs)

```csharp
        services.AddSingleton<IInventory, InMemoryInventory>();
        services.AddSingleton<ISalesRegister, InMemorySalesRegister>();
```

Estos contratos desacoplan a los consumidores de los mecanismos de almacenamiento. La persistencia duradera y la gestión de transacciones quedan fuera del alcance académico.

<a id="apartado-11"></a>

## 11. Aplicación de KISS, DRY y YAGNI

### 11.1. KISS

Se utiliza un único proyecto backend, organizado por carpetas funcionales. Las colecciones en memoria permiten seguir una venta desde su creación hasta el reporte dentro del mismo proceso. Los controladores, la inyección de dependencias y el procesamiento JSON se apoyan en componentes de .NET. El ejercicio se puede reproducir sin desplegar infraestructura distribuida. A cambio, el estado pertenece a una única ejecución.

### 11.2. DRY

`Product.ValidateQuantity` mantiene una regla común para cantidades positivas. El controlador la aplica antes de consolidar, el Builder la utiliza al incorporar productos y la línea la verifica al construirse. Las distintas entradas quedan cubiertas sin repetir la definición de la regla.

El historial y los reportes reutilizan `OrderItem.GetSubtotal` y `Order.GetTotal`. `NotificationCreator.Update` centraliza la redacción del mensaje que utiliza cada canal. `ExceptionMiddleware` centraliza la traducción de excepciones y `DataSeeder` reutiliza `OrderBuilder` para que los pedidos históricos sigan las mismas reglas de construcción que las compras actuales.

### 11.3. YAGNI

Las operaciones solicitadas se cubren mediante el inventario y el registro de ventas. Agregar una base de datos, una capa Repository adicional o una Unit of Work exigiría definir responsabilidades de persistencia y transacciones que exceden la demostración en memoria. Tampoco se requieren cuentas de usuario ni integración con pasarelas de pago. El mismo criterio permite omitir un Director y una interfaz adicional para Builder.

<a id="apartado-12"></a>

## 12. Integración y colaboración entre patrones

### 12.1. Recorrido de una compra

1. `OrdersController` convierte la solicitud en cantidades por ID y llama a `OrderFacade`. La fachada obtiene las copias de `IInventory` y las entrega a `OrderBuilder`.
2. La fachada consulta el siguiente identificador en `ISalesRegister`. Builder crea `Order` y la orden materializa sus líneas. Se descuentan las unidades y se registra la venta.
3. La fachada llama a `OrderPublisher.Notify`. Observer distribuye el pedido y cada `NotificationCreator` ejecuta `Update`. Factory Method resuelve el canal a través de `CreateChannel`.
4. El canal de correo implementa `INotificationChannel` mediante `EmailAdapter`, que traduce la llamada para `ExternalEmailService`. `InAppNotification` devuelve el mensaje a través de `Update` y `Notify`. La fachada lo entrega junto con la orden a `OrdersController`, que lo incluye en la respuesta de creación. React lo muestra en el comprobante.
5. En una petición posterior, `ReportsController` selecciona una estrategia. `SalesReportService` consulta el registro que recibió la venta y delega la agrupación. La compra puede finalizar sin calcular ningún reporte.

### 12.2. Relaciones entre patrones

| Patrón | Categoría | Problema resuelto | Clases principales | Patrones relacionados |
| --- | --- | --- | --- | --- |
| Builder | Creacional | Consolidar artículos antes de crear la orden. | `OrderBuilder`, `Order` | Facade dirige la construcción. |
| Factory Method | Creacional | Variar el canal con un mensaje común. | `NotificationCreator`, `EmailNotificationCreator`, `InAppNotificationCreator` | Observer inicia el envío y Adapter es uno de los productos. |
| Adapter | Estructural | Completar la firma del servicio de correo. | `EmailAdapter`, `ExternalEmailService` | Factory Method crea el adaptador. |
| Facade | Estructural | Ordenar las operaciones de compra. | `OrdersController`, `OrderFacade` | Utiliza Builder y activa Observer. |
| Observer | Comportamiento | Distribuir la venta a varios suscriptores. | `OrderPublisher`, `IOrderObserver`, `NotificationCreator` | Facade publica y Factory Method elige el canal. |
| Strategy | Comportamiento | Agrupar los ingresos con criterios distintos. | `SalesReportService`, `SalesByProductStrategy`, `SalesByDayStrategy` | Lee las ventas registradas por Facade, sin invocarla. |

Los roles dependen de la colaboración examinada. `NotificationCreator` es observador frente al publicador, creador frente a sus subclases y cliente frente al canal. `EmailAdapter` es simultáneamente un producto concreto de Factory Method y el adaptador del servicio de correo. Esta superposición permite conservar una sola implementación de cada responsabilidad.

<a id="apartado-13"></a>

## 13. Decisiones de diseño y adaptaciones de los patrones

| Decisión | Problema | Justificación | Principio relacionado |
| --- | --- | --- | --- |
| Builder fluido sin Director | Dos clientes conocen los datos y el momento de construcción. | La fachada y el cargador encadenan los pasos en su propio flujo. | KISS |
| Builder concreto sin interfaz adicional | Solo se construye una representación de la orden. | Una segunda abstracción repetiría las operaciones disponibles. | YAGNI |
| Strategy como parámetro | Dos solicitudes pueden requerir criterios diferentes. | La selección se limita a cada llamada al servicio compartido. | SRP |
| Observer junto a Factory Method | Los observadores comparten el texto y difieren en el canal. | Se reutiliza `Update` y se especializa `CreateChannel`. | DRY, OCP |
| Object Adapter | El proveedor requiere un asunto. | La traducción se concentra en un objeto que conserva la referencia al servicio. | SRP, ISP |
| Colaboradores inyectados en Facade | La coordinación necesita inventario, registro y publicador compartidos. | El constructor declara las dependencias y el contenedor las proporciona. | DIP para el almacenamiento |
| Contratos de almacenamiento | La compra y los reportes necesitan operaciones distintas sobre las colecciones. | Los consumidores usan `IInventory` e `ISalesRegister` sin acceder a las listas. | DIP |
| Separación por controladores | Cambiar una ruta puede afectar a la representación HTTP. | Cada controlador adapta un grupo de operaciones del backend. | SRP |
| Copias de `Product` | Una referencia compartida permitiría alterar el saldo fuera del inventario. | `Snapshot` aísla las consultas de los objetos almacenados. | Encapsulación |
| Consolidación por `Product.Id` | Copias diferentes pueden identificar el mismo artículo. | La clave entera conserva la primera referencia y acumula cantidades con control de desbordamiento. | Identidad de negocio, KISS |

`AddSingleton` determina la duración de un servicio dentro del contenedor. En esta aplicación se comparte una instancia por registro y proveedor de servicios. Las clases mantienen constructores accesibles y no controlan un punto global de acceso a una instancia única. Por ello, el uso del contenedor se considera una decisión de configuración y el análisis se limita a los seis patrones descritos.

<a id="apartado-14"></a>

## 14. Ejemplo de funcionamiento

### 14.1. Estado inicial del sistema

Al iniciar el sistema, `DataSeeder` registra los 12 productos de [products.json](../backend/OnlineStore.Api/Data/products.json) y reconstruye los 15 pedidos de [orders.json](../backend/OnlineStore.Api/Data/orders.json). El importe de cada línea se obtiene multiplicando la cantidad por el precio del producto identificado por `productId`. Las ventas históricas suman **24.245 Bs** y el mayor identificador de pedido es 15.

| Antigüedad en días (`daysAgo`) | 6 | 5 | 4 | 3 | 2 | 1 | 0 | Total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Ingresos (Bs) | 2.090 | 6.210 | 2.010 | 3.845 | 1.140 | 7.270 | 1.680 | 24.245 |

Los siete valores de antigüedad representan el día del arranque y los seis anteriores. El saldo disponible para una nueva compra se obtiene después de aplicar las ventas históricas.

### 14.2. Ejemplo de procesamiento de un pedido

En este escenario, el comprador utiliza `cliente@example.com` y solicita dos teclados mecánicos y tres mouse inalámbricos. Al tratarse de la primera compra tras el arranque, se espera que el pedido reciba el identificador **16**. Los precios proceden del inventario.

| Artículo | Saldo del JSON | Unidades históricas | Antes | Compra | Después | Precio unitario | Subtotal |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Teclado mecánico (1) | 25 | 4 | 21 | 2 | 19 | 350 Bs | 700 Bs |
| Mouse inalámbrico (2) | 40 | 8 | 32 | 3 | 29 | 150 Bs | 450 Bs |

El importe esperado del pedido es **1.150 Bs** (700 + 450). Si se registra la compra, los ingresos acumulados ascienden a **25.395 Bs** (24.245 + 1.150).

La fachada utiliza Builder para consolidar las cantidades de ambos productos y coordina el descuento y el registro. Observer comunica la venta, Factory Method crea los canales y Adapter incorpora el asunto del correo simulado. Para el pedido 16, el aviso InApp esperado en el comprobante es «Su pedido número 16 ha sido registrado correctamente». Tanto el reporte por producto como el reporte diario deben sumar **25.395 Bs**, aunque las dos variantes de Strategy agrupen las ventas con criterios distintos.

<a id="apartado-15"></a>

## 15. Conclusiones

La trazabilidad de RF-01 a RF-10 identifica las acciones que permiten registrar y consultar productos, reponer y descontar existencias, procesar y consultar pedidos, comunicar ventas y generar ambos reportes. La distinción entre saldo actual y precio histórico permite que las consultas de ingresos utilicen los valores de cada venta.

Los seis patrones distribuyen decisiones concretas. Builder concentra la preparación de la orden y Facade establece la secuencia de compra. Observer separa el registro de los avisos, Factory Method selecciona el canal mediante polimorfismo y Adapter resuelve la diferencia de firmas. La confirmación InApp llega a React en la respuesta de compra, mientras que el correo se simula en consola. La venta registrada conserva su validez si algún canal falla. Strategy permite consultar el mismo historial con dos criterios sin mantener una selección mutable en el servicio.

SOLID orienta la delimitación de contratos y responsabilidades. KISS, DRY y YAGNI explican la reutilización de reglas y la reducción de infraestructura en el ejercicio. El almacenamiento volátil, la simulación de correo y la ausencia de transacciones duraderas limitan el alcance de los resultados a la demostración académica.

<a id="apartado-16"></a>

## 16. Referencias

Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design patterns: Elements of reusable object-oriented software*. Addison-Wesley.

Kawaida Villegas, K. (s. f.-a). *Clase 1. Fundamentos de diseño de software* [Diapositivas 6–17]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada.

Kawaida Villegas, K. (s. f.-b). *Clase 2. Principios SOLID, diagramas de clases UML y composición sobre herencia* [Diapositivas 3–18]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada.

Kawaida Villegas, K. (s. f.-c). *Clase 3. Patrones de creación y código limpio* [Diapositivas de clase]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada. Factory Method (diapositivas 3–7), Builder (14–20) y Clean Code (31–33).

Kawaida Villegas, K. (s. f.-d). *Clase 4. Patrones de diseño estructurales* [Diapositivas de clase]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada. Adapter (diapositivas 2–10) y Facade (37–42).

Kawaida Villegas, K. (s. f.-e). *Clase 5. Antipatrones* [Material de clase]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada.

Kawaida Villegas, K. (s. f.-f). *Clase 6. Patrones de diseño de comportamiento* [Diapositivas de clase]. Design Principles and Patterns, Maestría en Ingeniería de Software Avanzada. Observer (diapositivas 33–37), Strategy (43–48) y sobreingeniería (49–50).
