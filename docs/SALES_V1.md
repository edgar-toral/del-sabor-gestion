# Ventas V1: arquitectura y operación

El módulo es parte del monolito ASP.NET Core/Angular. `DelSaborDbContext` es el único contexto principal y sus entidades se obtienen de la base existente. Los controladores usan DTOs y delegan reglas a servicios; los errores de validación y conflicto utilizan ProblemDetails.

## Flujos y snapshots

- Cotización aceptada → pedido → venta: el pedido copia la cotización y la venta copia el pedido.
- Cotización aceptada → venta: copia la cotización sin crear pedido; no se permite si ya existe pedido.
- Pedido directo → venta: el pedido usa el carrito y la venta copia el pedido.
- Venta directa y venta de plataforma: usan el mismo carrito, resolución de precios y evaluación de promociones.

Las operaciones nuevas resuelven precios y promociones mediante los motores existentes. Las conversiones posteriores copian snapshots y no recalculan. Los detalles históricos conservan referencias a los documentos de origen cuando existen. La cotización permanece aceptada al convertirse; las transiciones de venta no modifican el pedido.

## Estados y pagos

Las transiciones se centralizan en `QuoteStatusService`, `OrderStatusService` y `SaleStatusService`. Venta pasa de Registrada a Completada o Cancelada; estos dos son terminales. La situación financiera es independiente: SinPago, PagoParcial y Pagado se derivan de `PagoCliente`. Para una venta se suman sus movimientos por `VentaId`, incluso cuando también tienen `PedidoId`; no se suman dos veces. La cancelación conserva pagos y no hace reembolsos.

Las operaciones de pago revalidan el saldo bajo transacción y bloqueos SQL Server. Las pruebas InMemory no verifican la concurrencia ni las transacciones de SQL Server. El dashboard excluye ventas canceladas y muestra cobros vinculados a las ventas del periodo, independientemente de la fecha del pago; los pedidos y cotizaciones son una vista operativa actual.

## Folios y fechas

Cotizaciones y pedidos utilizan `venta.usp_ObtenerSiguienteFolio` mediante `FolioService` dentro de la transacción, con formato actual `COT-AAAA-NNNN` o `PED-AAAA-NNNN`. El procedimiento toma un bloqueo de aplicación. La venta todavía no tiene generador de folio: puede conservar `NULL` y la interfaz muestra su ID. Las fechas comerciales usan `America/Mexico_City`; los timestamps de auditoría se guardan en UTC. Los días de promoción siguen ISO: lunes 1 y domingo 7. Una lista vacía de días significa ningún día, por decisión previa del usuario.

## Plataforma

Una venta de plataforma conserva el total cobrado sin restar la comisión. Como no existe snapshot, la comisión y el neto mostrados son estimaciones con la configuración actual del canal. El modelo tampoco guarda referencia externa ni identifica el tipo de canal; se reconocen temporalmente Rappi, Uber Eats y DiDi Food por nombre.

## Endpoints principales

- `/api/ventas/cotizaciones`: consulta, creación, edición, estado y conversiones `/{id}/crear-pedido` y `/{id}/crear-venta`.
- `/api/ventas/pedidos`: consulta, creación, `/{id}/estado` y `/{id}/pagos`.
- `/api/ventas/ventas`: listado, creación, detalle, `/{id}/estado` y `/{id}/pagos`.
- `/api/ventas/dashboard`, `/api/ventas/canales`, y endpoints de carrito, precios y promociones del módulo.

## Deuda priorizada y límites de cierre

### Alta / bloqueante antes de uso real compartido

1. No hay autenticación ni autorización configuradas para la API; se requiere proteger datos y operaciones antes de exponerla.
2. Pagos y ventas directas carecen de idempotencia persistente. Reintentos o solicitudes concurrentes duplicadas pueden registrar movimientos/ventas repetidos cuando todavía existe saldo; deshabilitar botones no protege todas las solicitudes. Se requiere una solución transaccional y pruebas con SQL Server aislado.
3. No hay pruebas de integración simultáneas contra SQL Server para exclusión cotización→pedido/venta, bloqueo de pagos y rollback de folios. La exclusión entre caminos depende de que todos los procesos respeten el bloqueo de cotización; no existe constraint cruzada que cubra escritores externos.

### Media

- El procedimiento actual forma el consecutivo con cuatro caracteres (`RIGHT(..., 4)`): después de 9999 puede repetir sufijos y provocar colisiones; requiere revisión de BD antes de alcanzar ese volumen. El procedimiento no admite VTA.
- Registrar comisión histórica y referencia externa requiere acordar el esquema; los nombres de plataforma no son una clasificación robusta.
- Revisión de vulnerabilidades NuGet de `System.Security.Cryptography.Pkcs` 9.0.4 y actualización compatible.
- La definición de atraso por hora en detalle/listado difiere del filtro operativo y dashboard, que usan el inicio del día; acordar una regla única antes de cambiar comportamiento.
- Validar índices en BD para búsquedas y filtros frecuentes, en especial `Pedido.CotizacionId` y `Venta.CotizacionId`; revisar planes reales antes de proponer cambios. El modelo mapea índice único filtrado `Venta.PedidoId` y folios únicos.
- La UI no tiene target de pruebas configurado; faltan regresiones visuales en tablet y flujos manuales sobre datos de prueba aislados.

### Baja / siguiente fase

- Auditoría de motivos de cancelación, reembolsos y permisos finos. Inventario, POS y facturación corresponden a módulos posteriores.
- El presupuesto SCSS de pedidos se excede ligeramente; el build sigue funcionando.

La matriz y resultados de pruebas están en [SALES_V1_TEST_MATRIX.md](SALES_V1_TEST_MATRIX.md).
