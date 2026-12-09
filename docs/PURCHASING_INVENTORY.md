# Compras, pagos de socios e inventario

## Dependencias validadas

`CanalCompra`, `MedioPago` y `CuentaSocio` son independientes. `Compra` requiere proveedor; `CompraPago` requiere compra y medio de pago; los movimientos de socio se derivan de pagos hechos con un medio personal. `LoteInventario` y `MovimientoInventario` solo se crean al recibir una compra de insumos.

## Decisiones

- Crear una compra no altera inventario. `POST /api/erp/compras/{id}/recibir` crea lotes y movimientos dentro de una transacción.
- La recepción parcial no requiere una tabla nueva en este MVP: cada recepción crea un lote y la suma de `CantidadInicial` por detalle no puede superar la cantidad comprada. Esto también evita una doble recepción completa.
- Un pago con medio personal genera `GastoReembolsable` en la cuenta activa del propietario. Un reembolso genera un movimiento histórico `Reembolso`; el saldo se calcula a partir de movimientos.
- Las compras de tipo Activo/Gasto/Servicio no generan lote. La creación del registro `Activo` o `GastoNegocio` requiere una categoría existente, pero el formulario de compra actual no contiene esa selección. **OPEN QUESTION:** definir si la categoría se selecciona por línea de compra o en una pantalla posterior antes de automatizar esos registros.
- `CompraPago` impide que la suma de pagos supere el total. MSI conserva monto total y número de meses; no divide la deuda del negocio con el socio.

## API principal

- `/api/erp/canales-compra`
- `/api/administracion/medios-pago`
- `/api/administracion/cuentas-socios`
- `/api/erp/compras`, `/api/erp/compras/{id}/pagos`, `/api/erp/compras/{id}/recibir`
- `/api/erp/inventario`, `/api/erp/inventario/lotes`, `/api/erp/inventario/movimientos`, `/api/erp/inventario/ajustes`

## Límites actuales de API visibles en la interfaz

- `MedioPago` es el único módulo de esta área con `PUT` y `PATCH toggle-active`; por eso permite editar y activar/desactivar.
- `Compra` sólo expone creación, consulta, pagos y recepción. Para habilitar edición o cancelación se requieren `PUT /api/erp/compras/{id}` y una operación de cancelación o cambio de estado.
- `Inventario` expone el alta de ajustes, pero no edición ni desactivación de movimientos. Cualquier corrección debe registrarse como un nuevo ajuste trazable.
- `CuentaSocio` sólo expone alta, consulta de movimientos y reembolsos. Para editar o activar/desactivar cuentas se requieren `PUT /api/administracion/cuentas-socios/{id}` y `PATCH /api/administracion/cuentas-socios/{id}/toggle-active`.

# Next Dependencies

Con compras, lotes y movimientos disponibles, el siguiente bloque recomendable es **Productos + Recetas + Presentaciones**. Sus consumos y costos podrán basarse en insumos y lotes reales. Posteriormente se puede incorporar Producción, que consumirá lotes con estrategia FEFO y registrará producto terminado.
