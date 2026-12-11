# Listado de pedidos

`GET /api/ventas/pedidos` admite `search`, `estado`, `canalId`, `clienteId`, `fechaDesde`, `fechaHasta`, `entregaDesde`, `entregaHasta`, `operativo`, `sort`, `page` y `pageSize`. Los filtros por fecha incluyen ambos extremos. Los filtros de clientes y canales incluyen registros inactivos para permitir consultar históricos. El orden predeterminado es fecha de entrega ascendente, sin fecha al final, y después identificador descendente.

Los filtros rápidos `Hoy` y `Manana` usan días de calendario; `Proximos` incluye fechas posteriores a hoy y `Atrasados` fechas anteriores a hoy, excluyendo entregados y cancelados. El indicador `atrasado` compara la fecha y hora de entrega con la hora actual de Ciudad de México y también excluye esos dos estados. Por ello, un pedido con entrega hoy cuya hora ya pasó puede mostrar el indicador sin entrar en el filtro rápido `Atrasados`. No se cambia el estado almacenado.

El detalle muestra importes y descripciones históricas del pedido. La ruta `/ventas/pedidos/nuevo` permite crear pedidos directos.
