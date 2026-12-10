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

Las funcionalidades comparten `DelSaborDbContext` y las entidades generadas en `DelSabor.Infrastructure/Persistence`. La base de datos sigue siendo la fuente del esquema; no se crea un contexto independiente para este módulo. Canales, precios y administración de promociones están implementados; las demás carpetas son puntos de partida.

Precios administra `venta.PrecioProducto` mediante `GET/POST /api/ventas/precios`, `GET/PUT /api/ventas/precios/{id}`, `PATCH /api/ventas/precios/{id}/estado` y `GET /api/ventas/precios/opciones`. El listado acepta `productoId`, `tipo`, `clienteId`, `canalId`, `active`, `vigente` y `search`. Las fechas se interpretan por día calendario inclusivo en la zona de Ciudad de México. Al guardar se devuelve `posibleSolapamiento` como advertencia, no como bloqueo. El formulario permite combinar cliente, canal y rangos de cantidad; Cliente requiere cliente, Canal requiere canal, Volumen requiere cantidad mínima y Especial requiere motivo. Base conserva la restricción de no limitarse a cliente o canal. Los selectores permiten conservar una referencia inactiva existente al editar, pero no asignar otra inactiva.

`POST /api/ventas/precios/resolver` recibe `productoId`, `cantidad` positiva, `clienteId` y `canalVentaId` opcionales, y `fecha` opcional (`YYYY-MM-DD`). La fecha omitida utiliza el día actual de Ciudad de México. Devuelve `precioEncontrado` y la regla elegida, o precio e identificador nulos si no existe. La selección filtra por producto, estado y vigencia en base de datos; después aplica todas las condiciones presentes y ordena por prioridad ascendente, especificidad Cliente > Volumen > Canal > Especial > Base y, como desempate final, ID descendente. Una regla combinada debe cumplir todas sus condiciones. Los registros con tipo, prioridad o rangos inconsistentes se ignoran y se registran; los empates de prioridad se registran para revisión. El motor solo sugiere precios y no modifica transacciones ni aplica promociones.

`POST /api/ventas/precios/resolver/diagnostico` usa la misma solicitud y muestra reglas del producto, elegibilidad y razones; solo está disponible en Development y responde 404 en otros entornos. Puede exponer reglas comerciales, por lo que Development debe limitarse a entornos de confianza.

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

El primer segmento `ventas` identifica el módulo; el segundo identifica el recurso. Los recursos individuales agregarán `/{id}` y, cuando sea pertinente, sus recursos subordinados a continuación. Salvo canales, precios y administración de promociones, estas rutas son una convención prevista. Los controladores anteriores están excluidos de la compilación hasta que se adapten al esquema actual. Las reglas y endpoints de promociones están documentados en `docs/SALES_PROMOTIONS.md`.

Canales ofrece `GET` y `POST` en `/api/ventas/canales`, `GET` y `PUT` en `/{id}`, y `PATCH /{id}/estado` con `{ "activo": true }` o `{ "activo": false }`. El nombre es obligatorio y único; la comisión opcional admite de 0 a 100 con cuatro decimales. La desactivación conserva el registro y sus relaciones.

La lista administrativa incluye activos e inactivos por defecto y admite `search` (nombre) y `active=true|false`, combinables; `activo` se acepta como alias de compatibilidad y `active` prevalece si se envían ambos. Los futuros formularios comerciales deben consultar `GET /api/ventas/canales?active=true` y rechazar canales inactivos también en el servidor. La comisión es solo una referencia y no calcula rentabilidad ni liquidaciones. La aplicación compara nombres sin distinguir mayúsculas; para garantizar unicidad ante escrituras concurrentes, el índice único de la base también debe usar una intercalación que no distinga mayúsculas.

## Validación y errores

Los futuros controladores usarán `[ApiController]` y validaciones de sus solicitudes, siguiendo el patrón de los controladores existentes. Para validaciones y errores esperados deberán devolver códigos HTTP adecuados y respuestas `ProblemDetails` o `ValidationProblemDetails`, reutilizando la configuración común de la API. Las excepciones inesperadas seguirán pasando por el manejador global de `Program.cs`.

Actualmente ese manejador trata todas las excepciones no controladas como 500; no existe un mapeo activo de excepciones de negocio a 400, 404 o 409. Al implementar operaciones, devolver esos estados explícitamente o ampliar el manejo compartido cuando haga falta; no asumir que lanzar una excepción produce el estado esperado ni añadir otro middleware exclusivo de Ventas.
