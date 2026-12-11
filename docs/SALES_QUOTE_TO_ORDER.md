# Conversión de cotización a pedido

`POST /api/ventas/cotizaciones/{id}/crear-pedido` recibe `{ "fechaEntrega": null }`. Solo admite cotizaciones `Aceptada` con canal, líneas e importes válidos. La fecha del evento prevalece; si falta, se usa la fecha opcional recibida y, si tampoco se indica, queda nula. El pedido inicia `Pendiente` y la cotización permanece `Aceptada`.

La operación copia el encabezado y cada línea persistida, incluidos importes, descripción, personalización, referencias de precio y promoción, orden e identificadores de origen. No consulta motores de precios ni promociones. `GET /api/ventas/pedidos/{id}` lee el snapshot del pedido. El detalle de cotización informa del pedido existente y permite abrirlo; una segunda conversión devuelve 409 con el pedido en la propiedad `pedido` de ProblemDetails.

En SQL Server se toma un bloqueo de actualización sobre la cotización durante la búsqueda de pedidos y la creación transaccional de encabezado, líneas y folio. Esto serializa las conversiones concurrentes a través de esta API. El modelo existente no tiene un índice único por `CotizacionId`; otros procesos que inserten pedidos sin seguir este protocolo podrían crear duplicados. No se modifica el esquema automáticamente. El folio combina la identidad del pedido con un sufijo aleatorio y está protegido por el índice único existente de folios.
