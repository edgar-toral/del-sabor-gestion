# Módulo Ventas

Las funcionalidades de ventas se organizan por área, siguiendo el patrón de `Features` de la API. Cada carpeta puede contener sus controladores, contratos y servicios cuando se implementen, sin añadir capas vacías.

- `Channels`: canales de venta.
- `Pricing`: precios y condiciones de precio.
- `Promotions`: promociones y su aplicación.
- `Quotes`: cotizaciones y sus detalles.
- `Orders`: pedidos y sus detalles.
- `Sales`: ventas y sus detalles.
- `Payments`: pagos de clientes asociados al proceso comercial.

Cada área dispone de `Dtos` para solicitudes, respuestas y otros contratos de datos, y de `Services` para su lógica. Las interfaces se agregarán solo cuando exista una necesidad concreta.

Las funcionalidades comparten `DelSaborDbContext` y las entidades generadas en `DelSabor.Infrastructure/Persistence`. La base de datos sigue siendo la fuente del esquema; no se crea un contexto independiente para este módulo. Las carpetas son puntos de partida: todavía no exponen endpoints ni implementan reglas de negocio.

## Convención de rutas

Los controladores existentes usan `api`, un área funcional y nombres de recursos en español. Para este módulo se reservan rutas en minúsculas, en plural y con guiones cuando corresponda:

| Área | Ruta base prevista |
| --- | --- |
| Canales | `/api/ventas/canales` |
| Precios | `/api/ventas/precios` |
| Promociones | `/api/ventas/promociones` |
| Cotizaciones | `/api/ventas/cotizaciones` |
| Pedidos | `/api/ventas/pedidos` |
| Ventas | `/api/ventas/ventas` |
| Pagos de clientes | `/api/ventas/pagos` |

El primer segmento `ventas` identifica el módulo; el segundo identifica el recurso. Los recursos individuales agregarán `/{id}` y, cuando sea pertinente, sus recursos subordinados a continuación. Estas rutas son una convención prevista, no endpoints implementados. Los controladores anteriores están excluidos de la compilación hasta que se adapten al esquema actual.

## Validación y errores

Los futuros controladores usarán `[ApiController]` y validaciones de sus solicitudes, siguiendo el patrón de los controladores existentes. Para validaciones y errores esperados deberán devolver códigos HTTP adecuados y respuestas `ProblemDetails` o `ValidationProblemDetails`, reutilizando la configuración común de la API. Las excepciones inesperadas seguirán pasando por el manejador global de `Program.cs`.

Actualmente ese manejador trata todas las excepciones no controladas como 500; no existe un mapeo activo de excepciones de negocio a 400, 404 o 409. Al implementar operaciones, devolver esos estados explícitamente o ampliar el manejo compartido cuando haga falta; no asumir que lanzar una excepción produce el estado esperado ni añadir otro middleware exclusivo de Ventas.
