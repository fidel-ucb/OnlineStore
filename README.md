# OnlineStore

Proyecto académico de **Design Principles and Patterns** para gestionar pedidos de una tienda en línea con colecciones en memoria. El objetivo es explicar cómo se distribuyen las responsabilidades entre objetos y cómo se aplican seis patrones GoF junto con SOLID, KISS, DRY y YAGNI.

## Alcance

- Registrar y consultar productos, revisar existencias y reponer unidades.
- Procesar compras, descontar existencias y registrar las ventas.
- Mostrar la confirmación InApp en el comprobante y simular el correo en la consola del servidor.
- Consultar ingresos por producto o por día.

## Diseño del backend

El [diagrama general de clases](docs/diagrams/01-general.md) reúne 25 tipos en siete espacios de nombres. La [documentación académica](docs/documentacion-proyecto.md) explica los seis patrones y analiza la inversión de dependencias a partir del inventario y el registro de ventas.

| Categoría | Patrón | Aplicación |
| --- | --- | --- |
| Creacional | [Builder](docs/diagrams/02-builder.md) | Construir una orden y consolidar productos repetidos. |
| Creacional | [Factory Method](docs/diagrams/03-factory-method.md) | Delegar la creación del canal a cada creador concreto. |
| Estructural | [Adapter](docs/diagrams/04-adapter.md) | Traducir el envío común a la operación de correo simulada. |
| Estructural | [Facade](docs/diagrams/05-facade.md) | Coordinar la compra desde una operación. |
| De comportamiento | [Observer](docs/diagrams/06-observer.md) | Comunicar la venta a los suscriptores registrados. |
| De comportamiento | [Strategy](docs/diagrams/07-strategy.md) | Elegir cómo agrupar los ingresos en cada consulta. |

## Tecnologías

- **Backend** · C# y ASP.NET Core 10 con controladores, inyección de dependencias nativa y System.Text.Json.
- **Frontend** · React con JavaScript (`.js` y `.jsx`), Vite, CSS y Fetch API.
- **Versionado y documentación** · Git, Markdown y diagramas UML en Mermaid.

## Estructura

```text
OnlineStore/
├── backend/
│   ├── global.json
│   └── OnlineStore.Api/
│       ├── Abstractions/   IInventory e ISalesRegister
│       ├── Configuration/  Registro de servicios, JSON, CORS y arranque
│       ├── Contracts/      Cuatro contratos de entrada HTTP
│       ├── Controllers/    Productos, pedidos y reportes
│       ├── Data/           Almacenamiento en memoria, DataSeeder y dos JSON
│       ├── Domain/         Product, Order y OrderItem
│       ├── Middleware/     Manejo de excepciones
│       ├── Notifications/  Observadores, canal InApp y correo simulado
│       ├── Orders/         OrderBuilder y OrderFacade
│       ├── Reports/        Servicio y estrategias de reportes
│       ├── OnlineStore.Api.csproj
│       └── Program.cs
├── frontend/src/           Interfaz React y cliente HTTP
├── docs/
│   ├── diagrams/           Modelo general y seis patrones en Mermaid
│   └── documentacion-proyecto.md
└── README.md
```

`Program.cs` organiza el arranque. `ServiceRegistration` configura las dependencias y suscribe los dos observadores una vez. `ExceptionMiddleware` traduce excepciones a respuestas JSON. Los errores de validación automática de los controladores también incluyen el campo `message`.

| Controlador | Responsabilidad |
| --- | --- |
| `ProductsController` | Registra, consulta y repone productos mediante `IInventory`. |
| `OrdersController` | Valida las cantidades antes de consolidar líneas repetidas, invoca `OrderFacade` y consulta el historial mediante `ISalesRegister`. |
| `ReportsController` | Selecciona la estrategia por ruta y la entrega a `SalesReportService`. |

El contenedor comparte una instancia de `InMemoryInventory` para `IInventory` y otra de `InMemorySalesRegister` para `ISalesRegister`. El inventario devuelve copias de los productos y valida todas las cantidades agrupadas por ID bajo el mismo bloqueo que aplica los descuentos. La fachada serializa las compras desde la construcción hasta el registro. El siguiente ID es el máximo registrado más uno. Solo después de liberar el bloqueo se notifica a los observadores. El aviso InApp se devuelve únicamente en la respuesta de esa compra. Si falla un canal, el pedido sigue registrado y se muestra el comprobante.

## Datos de demostración

`DataSeeder` lee dos archivos desde el directorio de contenido una vez por arranque. El SDK web los incluye al publicar.

- [products.json](backend/OnlineStore.Api/Data/products.json) contiene los 12 productos con precios y existencias anteriores a las ventas.
- [orders.json](backend/OnlineStore.Api/Data/orders.json) contiene 15 pedidos con ID del 1 al 15, comprador, días de antigüedad, hora y líneas. Las fechas se distribuyen entre hoy y los seis días anteriores según la hora local del servidor. Si la hora de hoy aún no ha llegado, se utiliza la hora de inicio.

La carga usa `OrderBuilder` y los precios del catálogo. Cada pedido descuenta existencias una sola vez y se registra sin emitir avisos. Los dos reportes y el historial suman **Bs 24.245**. Quedan dos mousepads y ninguna impresora.

## Ejecutar la API

Se requiere el SDK de .NET 10 LTS (10.0.100 o posterior de la serie 10.0). El archivo `backend/global.json` selecciona la versión instalada compatible más reciente. Desde la raíz del repositorio, en PowerShell, ejecuta

```powershell
Set-Location backend/OnlineStore.Api
dotnet restore
dotnet build --no-restore
dotnet run --no-build
```

La API escucha en **http://localhost:5000**. Abre [la lista de productos](http://localhost:5000/api/products) para comprobar que responde. CORS admite el origen de desarrollo `http://localhost:5173`.

El inventario y las ventas se comparten entre solicitudes y se guardan solo en memoria. La API nunca escribe en los archivos JSON. Al detener el proceso con Ctrl+C se pierden los cambios de la sesión. Al reiniciar se recuperan los 12 productos y 15 pedidos de demostración.

## Ejecutar el frontend

Usa Node.js 24 y npm 11 (versiones verificadas 24.19.0 y 11.17.0). Mantén la API en ejecución. Desde la raíz del repositorio, en una segunda terminal PowerShell, ejecuta

```powershell
Set-Location frontend
npm install
npm run dev
```

Abre [OnlineStore](http://localhost:5173) usando `localhost` para que el origen coincida con CORS. El puerto 5173 debe estar disponible. Para compilar la interfaz, ejecuta `npm run build` en `frontend`. Los archivos generados quedan en `dist/`.

| Sección | Uso |
| --- | --- |
| Productos | Registra productos, busca por ID y repón unidades desde la tabla de inventario. |
| Nueva compra | Introduce el correo, añade productos, ajusta cantidades o retira líneas y confirma la compra. El servidor determina el importe final. |
| Pedidos | Expande cada pedido para ver los precios históricos, subtotales y total. |
| Reportes | Alterna entre los ingresos por producto y por día calculados por la API. |

Los importes se presentan en bolivianos (Bs) sin conversión. El navegador no guarda los datos. Cambiar de sección descarta una compra sin confirmar.

### Demostración en el navegador

1. Con el servidor recién iniciado, comprueba que haya 21 teclados mecánicos (ID 1) y 32 mouse inalámbricos (ID 2).
2. En **Nueva compra**, añade dos teclados y tres mouse e introduce `cliente@example.com`. Confirma el pedido 16 de Bs 1.150 y revisa el mensaje en el comprobante y el correo simulado en la consola del servidor.
3. Comprueba que queden 19 teclados y 29 mouse. Abre el detalle en **Pedidos**. Ambos reportes deben sumar Bs 25.395.
4. Intenta comprar un teclado y 30 mouse. El error de existencias debe dejar ambos saldos intactos.

## Endpoints

Las solicitudes POST usan `Content-Type: application/json`. Las respuestas usan nombres de propiedades en camelCase.

| Método | Ruta | Resultado correcto |
| --- | --- | --- |
| POST | `/api/products` | 201 · Registra y devuelve el producto. |
| GET | `/api/products` | 200 · Lista el inventario. |
| GET | `/api/products/{id}` | 200 · Consulta un producto y sus existencias. |
| POST | `/api/products/{id}/restock` | 200 · Repone unidades con `{"quantity":5}` y devuelve el producto. |
| POST | `/api/orders` | 201 · Devuelve el comprobante y, si se generó, el aviso InApp en `message`. |
| GET | `/api/orders` | 200 · Lista las compras sin el mensaje de confirmación. |
| GET | `/api/reports/by-product` | 200 · Agrupa ingresos por identificador y nombre. |
| GET | `/api/reports/by-day` | 200 · Agrupa ingresos por fecha local del servidor (`yyyy-MM-dd`). |

Los errores incluyen un campo `message`. La API devuelve 400 para datos inválidos, 404 cuando falta un producto, 409 por identificador duplicado o existencias insuficientes y 500 ante un error inesperado.

## Ejemplo de compra

Como alternativa a la demostración en el navegador, inicia la API y envía la primera compra desde otra terminal PowerShell. El servidor toma los precios del inventario.

```powershell
$api = 'http://localhost:5000/api'

$order = @'
{
  "customerEmail": "cliente@example.com",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 2, "quantity": 3 }
  ]
}
'@
Invoke-RestMethod -Method Post -Uri "$api/orders" -ContentType 'application/json' -Body $order
```

El pedido suma Bs 1.150 (2 × 350 + 3 × 150). El servidor asigna la fecha actual a las compras HTTP. La fecha histórica solo se admite durante la construcción interna.

## Ajustes respecto al UML inicial

Las propiedades automáticas evitan duplicar campos. `OrderBuilder` consolida las cantidades por `Product.Id` y entrega los valores del diccionario a `Order` como colección de solo lectura. El constructor interno de `Order` crea una sola vez cada `OrderItem` inmutable y conserva las líneas en una colección de solo lectura. El publicador usa un conjunto para evitar suscripciones repetidas. Los contratos JSON y la sincronización en memoria son detalles de la API y de la ejecución compartida.

## Estado

El desarrollo funcional y las refactorizaciones han finalizado. El documento académico incluye los siete diagramas Mermaid y un ejemplo de compra con los datos iniciales.
