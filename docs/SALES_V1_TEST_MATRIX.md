# Matriz de pruebas integrales de Ventas

La suite usa EF Core InMemory y servicios reales salvo el generador de folios simulado. La prueba de extremo a extremo vive en `SalesEndToEndServiceTests`; no escribe datos de prueba en la base configurada. Las comprobaciones HTTP indicadas al final son de lectura.

| Caso | Precondiciones | Acción | Resultado esperado | Resultado real | Estado |
|---|---|---|---|---|---|
| Flujo comercial completo | Cliente, canal, dos productos, precios y 2x1 | Crear y aceptar cotización; crear y avanzar pedido; registrar anticipo; generar venta; abonar, entregar, liquidar y completar | Estados, importes y relaciones coherentes | Se conservaron snapshots; tres pagos suman 45 y dashboard muestra 45 | Aprobado, servicios InMemory |
| Precio manual e histórico | Referencia 50, manual 45 con motivo | Cambiar precio y nombre tras crear pedido; generar venta | Referencia 50, utilizado 45, motivo y descripción histórica | Se conservaron en venta | Aprobado, servicios InMemory |
| Promoción histórica | 2x1 con descuento 35 | Desactivar promoción antes de generar venta | Conservar promoción y descuento | Se conservaron | Aprobado, servicios InMemory |
| Precio base, canal, cliente, volumen y prioridad | Reglas de precio configuradas | Calcular carrito con distintos contextos | Seleccionar regla aplicable de mayor prioridad | Cubierto por `PriceResolutionTests`, `CommercialCartTests`, `DirectSaleTests` | Aprobado, servicios InMemory |
| Sin precio y ajuste sin motivo | Producto sin regla o precio manual sin motivo | Calcular carrito | Rechazar sin convertir automáticamente a cero | Carrito inválido | Aprobado, servicios InMemory |
| Promoción 2x1 | Precios 45/35; 45/35/32/30; 45/35/30; cantidad agrupada | Evaluar promoción | Descuentos 35, 65, 35 y agrupación por unidades | Valores verificados por `PromotionEvaluationTests` | Aprobado, servicios InMemory |
| Promociones por día, canal y categoría; no stacking | Promociones con alcance configurado | Evaluar fechas, canales y productos | Aplicar solo si son elegibles, sin apilar sobre unidades consumidas | `PromotionEvaluationTests` y `CommercialCartTests` | Aprobado, servicios InMemory |
| Días vacíos | Promoción sin filas en `PromocionDiaSemana` | Evaluar cualquier día | Ningún día, según instrucción previa del usuario | Descuento cero | Aprobado; contradice el caso 27 del nuevo documento, pendiente de decisión si se desea cambiar la regla |
| Estados de cotización | Cotizaciones abiertas y vencidas | Cambiar estado o expirar | Solo transiciones permitidas; aceptadas no expiran | `QuoteStatusTests` | Aprobado, servicios InMemory |
| Estados y atraso de pedido | Pedido en distintos estados | Avanzar/cancelar; consultar atraso | Transiciones permitidas y entregado no atrasado | `OrderStatusTests`, `OrderQueryTests` | Aprobado, servicios InMemory |
| Pagos de pedido | Total 1000 | Anticipo 300, abono 400, liquidación 300 y pago extra | Pagado 1000; rechazar extra | `OrderPaymentTests` | Aprobado, servicios InMemory |
| Pagos heredados y de venta | Pedido con anticipos | Convertir y abonar desde venta | Asociar los mismos registros; no duplicar | `OrderToSaleTests`, `SalePaymentTests` y flujo integral | Aprobado, servicios InMemory |
| Estados de venta y pagos | Ventas registrada, completada y cancelada | Completar/cancelar y registrar pagos | Estado financiero independiente; conservar pagos; cancelar bloquea nuevos | `SaleStatusTests` | Aprobado, servicios InMemory |
| Venta directa | Producto, canal y cliente opcional | Crear venta | Origen Directa, sin pedido/cotización; snapshot | `DirectSaleTests` | Aprobado, servicios InMemory |
| Venta desde cotización y exclusión de doble camino | Cotización aceptada | Crear venta, repetir o intentar pedido; o crear pedido primero | Una sola vía comercial | `QuoteToSaleTests` y flujo integral | Aprobado secuencial, servicios InMemory |
| Doble conversión pedido y venta | Cotización o pedido ya convertidos | Repetir operación | Devolver conflicto y no duplicar | `OrderFromQuoteTests`, `OrderToSaleTests`, flujo integral | Aprobado secuencial, servicios InMemory |
| Plataforma | Canal Rappi activo, precio y comisión configurados | Crear venta y cambiar comisión/precio | Precio de canal; comisión estimada sin alterar total; snapshot comercial | `PlatformSaleTests` | Aprobado, servicios InMemory |
| Dashboard | Ventas válidas/canceladas, pagos y pedidos | Consultar periodos | Excluir canceladas y no duplicar pagos; pedidos operativos actuales | `SalesDashboardTests` | Aprobado, servicios InMemory |
| Folios | Generador simulado | Generar secuencias y cambiar año | COT/PED anuales únicos | `FolioServiceTests`; formato COT/PED en flujo integral | Aprobado solo con simulador; no demuestra concurrencia real ni rollback SQL |
| API y validación | API local, sin insertar datos | Consultar ventas, ID inexistente, paginación inválida, dashboard | HTTP 200, 404, 400, 200 | HTTP 200, 404, 400, 200 | Aprobado en servicio local |
| Frontend automatizado | `npm test` | Ejecutar suite | Tests disponibles | Angular informa que no hay proyecto/target de pruebas | Pendiente: no hay infraestructura configurada |
| Competencia real pedido vs venta y doble pago | SQL Server de pruebas aislado | Solicitudes simultáneas y fallos con rollback | Un único documento y saldo sin sobrepago | No ejecutado: no se dispone de base aislada configurada | Pendiente |
| Reintento tras respuesta perdida | Pago o venta directa ya confirmado en servidor | Reenviar la misma solicitud | Evitar duplicado | No existe clave persistida para pagos o ventas directas | Riesgo pendiente |
| Formato de folio de venta | Esquema y procedimiento actuales | Crear venta | Usar mecanismo existente | `Folio` es nulo: procedimiento solo admite COT/PED | Limitación existente |

Las pruebas InMemory no verifican restricciones, bloqueos, transacciones o concurrencia de SQL Server. No se realizaron inserciones de prueba en la base de datos configurada. El dashboard invoca la expiración de cotizaciones habitual del proyecto.
