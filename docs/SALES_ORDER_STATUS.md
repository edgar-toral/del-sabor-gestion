# Estados operativos de pedidos

`PATCH /api/ventas/pedidos/{id}/estado` recibe `{ "estado": "Confirmado" }`. Las transiciones son: `Pendiente → Confirmado/Cancelado`, `Confirmado → Programado/EnProduccion/Cancelado`, `Programado → EnProduccion/Cancelado`, `EnProduccion → Listo` y `Listo → Entregado`. `Entregado` y `Cancelado` son terminales. Las demás transiciones devuelven 409 con ProblemDetails; un pedido inexistente devuelve 404.

Para confirmar se requiere canal existente, fecha de entrega, líneas y valores guardados coherentes. La comprobación utiliza el snapshot y no vuelve a consultar precios ni promociones. El backend lee el estado desde la base y, en SQL Server, bloquea el encabezado durante la transición. Los cambios se registran sin datos de clientes. El indicador de atraso se calcula por separado y deja de mostrarse en pedidos entregados o cancelados.

No se crean movimientos de inventario, órdenes de producción, pagos ni ventas. El modelo actual no tiene un campo específico de motivo de cancelación; no se altera el esquema ni se sobrescriben las observaciones para este flujo.
