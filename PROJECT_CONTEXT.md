# Del Sabor Pastelería — Sistema Integral de Gestión

> **Documento maestro de contexto**  
> Estado: inicial · Alcance: funcional, técnico y visual  
> Este documento es la fuente de referencia para personas y agentes de IA que trabajen en el proyecto. Antes de cambiar una decisión aquí descrita, documentar el motivo y su impacto.

## 1. Visión y propósito

Del Sabor Pastelería requiere una plataforma única, modular y progresiva para centralizar su operación. No busca solo sustituir registros manuales: debe convertir la operación diaria en información confiable para planear, controlar costos, reducir desperdicio, atender mejor a los clientes y tomar decisiones.

La plataforma reunirá tres áreas que comparten una misma fuente de datos:

| Área | Propósito | Flujo representativo |
|---|---|---|
| **ERP** | Operación interna, abastecimiento, inventario, producción y costos | Pedido → producción → consumo/inventario |
| **CRM** | Relación comercial con clientes y prospectos | Cliente → cotización → pedido |
| **POS** | Venta directa y caja | Venta → pago → ticket → salida de inventario |

ERP, CRM y POS no deben partir como aplicaciones independientes. La dirección inicial es **una plataforma integrada bajo un monolito modular**.

## 2. Contexto del negocio

Del Sabor Pastelería ha operado durante años principalmente de forma manual, sin un sistema administrativo estructurado. Participan tres socios en la operación.

La oferta incluye pasteles personalizados y estándar, postres, cupcakes, pedidos para bodas, graduaciones y eventos, degustaciones y productos seleccionados para plataformas de comida. Se contempla operar con Rappi, DiDi Food y Uber Eats; la disponibilidad de un producto puede variar por canal.

También atiende clientes comerciales e intermediarios —por ejemplo, buffets, organizadores de eventos y negocios de banquetes— que pueden tener precios preferenciales, descuentos por volumen o condiciones especiales. Se planean campañas para temporadas como Navidad, Día de las Madres, San Valentín, graduaciones y Día del Padre.

## 3. Objetivos

- Organizar la operación y reducir errores manuales.
- Conocer el inventario real, sus lotes y caducidades; reducir desperdicio.
- Controlar compras, costos, gastos, activos y pagos relacionados con el negocio.
- Estandarizar recetas, producción y trazabilidad de consumos reales.
- Mejorar la atención, cotización, seguimiento y condiciones comerciales de clientes.
- Controlar ventas, caja, pagos y canales de venta.
- Conocer rentabilidad, márgenes y desempeño por producto y canal cuando existan datos suficientes.
- Profesionalizar el negocio mediante información operativa confiable.

## 4. Alcance funcional progresivo

### ERP

- Catálogos de productos, categorías, insumos, unidades, recetas, presentaciones y empaques.
- Proveedores, compras, lotes, inventario, caducidades, movimientos y mermas.
- Órdenes de producción, consumo esperado/real y producto terminado.
- Costos, gastos, activos y pagos relacionados con el negocio; no contabilidad completa.
- Empleados, reportes operativos y dashboard de forma progresiva.

### CRM

- Clientes, contactos, prospectos, solicitudes, oportunidades y su historial.
- Cotizaciones, seguimiento, conversión a pedido y condiciones comerciales.
- Precios preferenciales, descuentos por volumen, degustaciones y tareas comerciales.
- Campañas, fechas especiales y marketing.

### POS

- Venta directa desde mostrador, carrito, descuentos, promociones y pagos.
- Apertura/cierre de caja, movimientos, corte, tickets y reimpresión.
- Devoluciones, ventas rápidas e historial de ventas cuando se definan sus reglas.
- Integración conceptual con clientes, precios, promociones e inventario.
- Integraciones con Rappi, DiDi Food y Uber Eats solo cuando convengan y estén definidas.

## 5. Procesos de negocio principales

### Comercial a entrega

```text
Cliente/prospecto → solicitud u oportunidad → cotización → pedido
→ pago(s) → producción (si aplica) → entrega/venta
```

Una cotización puede no convertirse en venta. Cuando se acepta, debe originar un pedido sin recapturar los datos.

### Abastecimiento e inventario

```text
Proveedor + compra → detalle de compra → lote de inventario
→ movimiento físico → consumo/merma/caducidad/ajuste/devolución
```

Una compra es una transacción comercial; un movimiento representa un cambio físico. Son conceptos distintos.

### Producción

```text
Pedido o planeación → orden de producción → consumo esperado desde receta
→ consumo real → lote de producto terminado → movimientos/venta/merma
```

### Venta POS

```text
Apertura de caja → productos → cliente opcional → promoción/descuento
→ pago → ticket → salida de inventario → cierre/corte de caja
```

## 6. Reglas y conceptos de dominio ya definidos

| Tema | Regla o decisión |
|---|---|
| Insumo | Usar **Insumo** como término general: ingrediente, presentación, empaque, decoración, consumible u otro. |
| Producto y receta | No son equivalentes. Una receta tiene rendimiento; un producto puede usar receta y presentación. |
| Presentación | Caja, base, sticker, bolsa, tenedor y materiales similares forman parte del costo del producto, pero no se mezclan conceptualmente con ingredientes de receta. |
| Lotes | Un insumo es único aunque se compre a varios proveedores. Cada compra puede crear lotes con costo, cantidades y caducidad propios. |
| Caducidad | Los lotes deben soportar fecha de entrada, fecha de caducidad, cantidad inicial/disponible, costo y compra de origen. Aplicar FEFO cuando corresponda. |
| Inventarios | Mantener separados inventario de insumos y de producto terminado. Ambos requieren lotes, movimientos y mermas. |
| Compras | Pueden clasificarse como inventario, activo, gasto, servicio u otro. Un activo —por ejemplo, una tablet— no entra al inventario de insumos. |
| Compra y pago | Proveedor, canal de compra, pagador y medio de pago son entidades/conceptos independientes. Un socio que paga no se convierte en proveedor. |
| MSI | Conservar monto, número de meses, medio de pago y referencia. No confundir la deuda del socio con el banco y la posible deuda del negocio con el socio. |
| Clientes | Tipos iniciales: particular, empresa, buffet, intermediario u otro. Conservar contacto e historial comercial. |
| Cotizaciones | Estados iniciales: borrador, enviada, aceptada, rechazada, expirada y cancelada. |
| Pedidos | Tipos posibles: venta directa, evento, plataforma y degustación. Estado operativo independiente del financiero. |
| Pagos de clientes | Soportar anticipo, abono, liquidación y reembolso. El saldo se deriva de `Pedido.Total - SUM(Pagos)`; no usar solo `IsPaid`. |
| Producción | Distinguir consumo esperado (receta) de consumo real. La diferencia revela variación, error o merma. |
| Degustaciones | Pueden costar $0 y aun así tener costo real. Registrar cliente, productos, insumos/presentación, costo y resultado comercial. |
| Precios | El precio puede depender de producto, cliente, canal, cantidad, vigencia y promoción; no almacenar únicamente `Producto.Precio`. |
| Promociones | Inicio: porcentaje, monto, precio fijo, 2x1, NxM y combo. No construir un motor complejo antes de necesitarlo. |
| Canales | Pastelería, Rappi, DiDi Food, Uber Eats, WhatsApp, Facebook, Instagram y teléfono. Un producto puede estar habilitado solo en algunos. |
| Caja | Modelar Caja, SesiónCaja, MovimientoCaja, Venta y Pago. Cierre compara efectivo esperado, contado y diferencia. |

### Ejemplo de lote

```text
Harina disponible: 110 kg
  Lote A: 100 kg, proveedor A, $20/kg
  Lote B:  10 kg, proveedor B, $23/kg
```

Relación conceptual: `Insumo → LoteInventario → CompraDetalle → Compra → Proveedor`.

### Estados iniciales de pedido

- Operativos: pendiente, confirmado, en producción, listo, entregado, cancelado.
- Financieros: sin pago, pago parcial, pagado, sobrepagado (si llegara a ocurrir).

## 7. Arquitectura y tecnologías

### Decisión arquitectónica

Comenzar con un **monolito modular**. El tamaño actual del negocio no justifica microservicios, service mesh, Kubernetes, Kafka ni infraestructura distribuida compleja. La modularidad interna debe permitir evolución futura sin adoptar distribución prematuramente.

```text
Angular Frontend
      │ HTTPS / REST + JSON
      ▼
ASP.NET Core Web API
      ▼
Application / Business Logic
      ▼
Domain
      ▼
Infrastructure → Entity Framework Core → SQL Server / Azure SQL
```

| Capa | Tecnología/dirección |
|---|---|
| Backend | .NET LTS compatible con el entorno, ASP.NET Core Web API, C# |
| Datos | Entity Framework Core; SQL Server y Azure SQL cuando aplique |
| Frontend | Angular moderno y soportado, TypeScript, HTML, SCSS/CSS |
| Comunicación | REST sobre HTTPS, JSON, contrato OpenAPI/Swagger |
| Identidad | ASP.NET Core Identity o equivalente y JWT/mecanismo compatible al implementar autenticación |
| Versionado | Git y GitHub; commits pequeños y claros |
| CI/CD | GitHub Actions posteriormente: build → tests → publish → deploy |

No fijar versiones exactas de .NET o Angular sin verificar el entorno o acordarlo explícitamente.

Una posible estructura, que puede simplificarse si no agrega claridad:

```text
src/
  DelSabor.Api
  DelSabor.Application
  DelSabor.Domain
  DelSabor.Infrastructure
frontend/
  del-sabor-web
tests/
  DelSabor.UnitTests
  DelSabor.IntegrationTests
```

Prioridad: **claridad sobre cantidad de capas**. No se requiere crear múltiples proyectos `.csproj` desde el primer día.

### Principios técnicos

- `DbContext` cubre gran parte de Repository y Unit of Work; no añadir un repositorio genérico por tradición.
- Evitar stored procedures salvo necesidad concreta de negocio o rendimiento; usar views si aportan valor.
- Usar DTOs, request models y response models; no exponer entidades EF como contratos HTTP.
- Aplicar Dependency Injection, bajo acoplamiento y alta cohesión; SOLID solo cuando aclare el diseño.
- No usar CQRS, MediatR ni eventos de dominio por defecto.
- Usar transacciones en procesos críticos y `async/await` para I/O.
- Las reglas críticas se validan en backend; el frontend complementa, no sustituye, dicha validación.
- Preferir Data Annotations cuando basten; considerar FluentValidation solo para reglas complejas.
- Manejar errores centralizadamente con ProblemDetails, códigos HTTP apropiados, errores de validación y logging.
- Empezar con `ILogger<T>` y logs estructurados; Serilog/Application Insights se evaluarán después.

### Convenciones de API

La API será RESTful cuando sea razonable. Ejemplos de rutas, no contratos finales:

```text
/api/products          /api/products/{id}
/api/ingredients       /api/recipes       /api/suppliers
/api/purchases         /api/inventory      /api/inventory/movements
/api/inventory/lots    /api/customers      /api/quotes
/api/orders            /api/production-orders
/api/sales             /api/payments       /api/cash-registers
```

Ejemplo de error conceptual:

```json
{
  "type": "validation_error",
  "title": "Validation failed",
  "status": 400,
  "errors": { "quantity": ["Quantity must be greater than zero."] }
}
```

### Pruebas

Backend: considerar xUnit, FluentAssertions, pruebas de integración, API y reglas de negocio; Moq/NSubstitute únicamente si hacen falta. Frontend: usar herramientas modernas compatibles con Angular y priorizar lógica relevante, formularios, servicios y flujos críticos.

## 8. Módulos conceptuales

| Dominio | Submódulos |
|---|---|
| Shared/Core | Usuarios, seguridad, unidades de medida, configuración y auditoría |
| ERP/Catalog | Productos, categorías, insumos y unidades |
| ERP/Recipes | Recetas, ingredientes, rendimiento y presentación |
| ERP/Procurement | Proveedores, compras y presentaciones de compra |
| ERP/Inventory | Inventario, lotes, caducidades, movimientos y mermas |
| ERP/Production | Órdenes, consumo esperado/real y producto terminado |
| ERP/Finance | Costos, gastos, activos y pagos de socios; no contabilidad completa |
| CRM | Clientes, contactos, solicitudes, oportunidades, cotizaciones, seguimiento, condiciones, degustaciones y marketing |
| POS | Ventas, detalle, caja, sesiones, movimientos, pagos y tickets |

## 9. Diseño visual y experiencia

La interfaz debe sentirse como **pastelería moderna + herramienta profesional de gestión**, no como software contable antiguo. Debe ser moderna, limpia, elegante, cálida, amigable y sencilla.

| Elemento | Dirección |
|---|---|
| Paleta | Rosa pastel/malva como principal; crema como secundaria; lavanda o durazno como acento; verde pastel para éxito. |
| Accesibilidad | El contraste y la legibilidad tienen prioridad sobre el uso literal de tonos pastel. Errores deben ser claramente visibles. |
| Componentes | Bordes redondeados, tarjetas, espacios amplios, sombras ligeras, iconografía limpia, tablas y formularios legibles. |
| Evitar | Exceso de bordes/colores, tablas saturadas, gradients excesivos, diseño infantil y animaciones innecesarias. |
| Responsive | Prioridad a computadoras, laptops y tablets. POS táctil: botones importantes grandes, búsqueda rápida y pocos clics. |

Componentes reutilizables sugeridos: `PageHeader`, `DataTable`, `SearchBar`, `FilterPanel`, `StatusBadge`, `MoneyDisplay`, `ConfirmDialog`, `ProductCard`, `CustomerSelector`, `SupplierSelector`, `DatePicker`, `EmptyState`, `LoadingState`, `ErrorState` y `Pagination`. No volverlos tan genéricos que resulten difíciles de usar.

Navegación inicial sujeta a validación UX:

```text
Dashboard
ERP: Productos, Recetas, Insumos, Inventario, Compras, Proveedores, Producción, Activos, Gastos
CRM: Clientes, Oportunidades, Cotizaciones, Seguimientos, Degustaciones, Campañas
POS: Nueva venta, Caja, Tickets, Historial
Ventas: Pedidos, Plataformas, Pagos, Canales
Análisis: Dashboard, Reportes
Configuración
```

## 10. Modelo conceptual de datos

El siguiente diagrama es conceptual; no equivale aún a un esquema físico definitivo.

```mermaid
erDiagram
  Usuario ||--o{ CompraPago : registra
  UnidadMedida ||--o{ Insumo : mide
  CategoriaInsumo ||--o{ Insumo : clasifica
  CategoriaProducto ||--o{ Producto : clasifica
  Producto ||--o{ ProductoReceta : usa
  Receta ||--o{ ProductoReceta : asignada
  Receta ||--o{ RecetaIngrediente : contiene
  Insumo ||--o{ RecetaIngrediente : componente
  Producto ||--o{ ProductoPresentacion : requiere
  Insumo ||--o{ ProductoPresentacion : material
  Proveedor ||--o{ ProveedorInsumo : ofrece
  Insumo ||--o{ ProveedorInsumo : ofrecido
  Proveedor ||--o{ Compra : provee
  Compra ||--o{ CompraDetalle : contiene
  Compra ||--o{ CompraPago : tiene
  MedioPago ||--o{ CompraPago : usa
  CompraDetalle ||--o{ LoteInventario : origina
  LoteInventario ||--o{ MovimientoInventario : registra
  CategoriaActivo ||--o{ Activo : clasifica
  Cliente ||--o{ Cotizacion : solicita
  Cotizacion ||--o{ CotizacionDetalle : contiene
  Cotizacion ||--o| Pedido : convierte
  Pedido ||--o{ PedidoDetalle : contiene
  Pedido ||--o{ Pago : recibe
  PedidoDetalle ||--o{ OrdenProduccion : requiere
  OrdenProduccion ||--o{ ConsumoProduccion : consume
  OrdenProduccion ||--o{ LoteProductoTerminado : produce
  LoteProductoTerminado ||--o{ MovimientoProductoTerminado : mueve
  CanalVenta ||--o{ ProductoCanal : habilita
  Producto ||--o{ ProductoCanal : disponible
  Producto ||--o{ PrecioProducto : tiene
  Promocion ||--o{ PromocionProducto : aplica
  Producto ||--o{ PromocionProducto : participa
  VentaPOS ||--o{ VentaDetalle : contiene
  VentaPOS ||--o{ Pago : recibe
  Caja ||--o{ SesionCaja : abre
  SesionCaja ||--o{ MovimientoCaja : registra
  Campania ||--o{ CampaniaProducto : incluye
  Producto ||--o{ CampaniaProducto : promocionado
  Campania ||--o{ TareaCampania : planifica
```

## 11. Roadmap

| Etapa | Alcance |
|---|---|
| **MVP 1 — ERP Base** | Usuarios básicos, unidades, categorías, insumos, productos, recetas, presentaciones, proveedores, compras, inventario, lotes y caducidades. |
| **MVP 2 — CRM/Ventas** | Clientes, solicitudes, cotizaciones, seguimiento, precios, pedidos y pagos. |
| **MVP 3 — Producción** | Órdenes, consumo esperado/real, mermas y producto terminado. |
| **MVP 4 — POS** | Venta rápida, caja, pagos, tickets, promociones básicas e inventario integrado. |
| **MVP 5 — Plataformas/rentabilidad** | Canales, Rappi, DiDi, Uber Eats, comisiones, costos, márgenes y rentabilidad por canal. |
| **MVP 6 — Crecimiento** | Degustaciones, marketing, campañas, tareas, dashboard y reportes avanzados. |

## 12. Uso responsable de IA

La IA será copiloto, no sustituto de comprensión del equipo. Puede apoyar en análisis de conversaciones y requerimientos, descubrimiento de escenarios y preguntas, revisión de modelo/arquitectura, diagramas, scaffolding, DTOs, endpoints, componentes Angular, refactorización, casos de prueba, edge cases, revisión de bugs/seguridad/rendimiento y documentación (ADRs, API docs, README y user stories). Las decisiones importantes deben seguir siendo comprensibles y verificables por el equipo.

## 13. Documentación futura sugerida

No crear estos archivos todavía. Cuando el proyecto lo requiera, organizar:

```text
/docs
  PROJECT_CONTEXT.md
  ARCHITECTURE.md
  DATABASE_DESIGN.md
  BUSINESS_RULES.md
  MVP_SCOPE.md
  API_GUIDELINES.md
  UI_DESIGN_SYSTEM.md
  SECURITY.md
  TESTING_STRATEGY.md
/docs/modules/{erp,crm,pos,inventory,production,sales,customers}/
```

## 14. Non-Goals / fuera de alcance actual

- Microservicios, Kubernetes, event sourcing, CQRS por defecto y MediatR por obligación.
- Sistema contable completo, nómina completa o facturación fiscal completa sin requisitos definidos.
- Integración de hardware POS antes de definirla.
- Implementar toda la plataforma simultáneamente.
- Tablas exclusivas de dashboard sin necesidad; los indicadores deben provenir inicialmente de datos operativos.
- Duplicar datos calculables o crear abstracciones sin justificación.
- Generar cientos de archivos antes de definir el dominio.

## Decisions Made

- Se construirá un sistema integrado ERP + CRM + POS como una sola plataforma modular.
- Backend: .NET / ASP.NET Core Web API en C#; acceso a datos con Entity Framework Core.
- Base de datos: SQL Server y Azure SQL cuando sea conveniente.
- Frontend: Angular con TypeScript; comunicación REST/JSON sobre HTTPS y OpenAPI/Swagger.
- Arquitectura inicial: monolito modular.
- La interfaz tendrá una dirección pastel, elegante, amigable y accesible.
- Inventario basado en lotes, con caducidades y FEFO cuando corresponda.
- Producto, receta, precio, insumo y lote son conceptos separados.
- Proveedor, canal de compra, pagador y medio de pago son conceptos separados.
- Inventario de insumos, producto terminado y activos son conceptos separados.
- El costo de presentación forma parte del costo del producto.
- Compra y movimiento físico de inventario se registran por separado.
- Estado operativo y estado financiero de pedidos se mantienen independientes.

## Open Questions

Cada punto debe resolverse explícitamente antes de codificar reglas dependientes.

- **OPEN QUESTION:** ¿Cuál será la estrategia exacta de escalamiento de recetas, especialmente para pasteles personalizados por tamaño, personas, configuración y diseño?
- **OPEN QUESTION:** ¿Qué método de costeo se aplicará a inventario y producción?
- **OPEN QUESTION:** ¿Cómo se asignarán costos indirectos?
- **OPEN QUESTION:** ¿Cuáles son los roles, permisos y reglas de auditoría requeridos?
- **OPEN QUESTION:** ¿Cómo se manejarán impuestos y, posteriormente, facturación?
- **OPEN QUESTION:** ¿Qué integración, alcance y sincronización tendrán Rappi, DiDi Food y Uber Eats?
- **OPEN QUESTION:** ¿Cómo será impresión/reimpresión de tickets y qué hardware se usará?
- **OPEN QUESTION:** ¿Cuáles son las políticas de devolución, cancelación y reembolso?
- **OPEN QUESTION:** ¿Cuándo y cómo se reservará inventario para pedidos futuros?
- **OPEN QUESTION:** ¿Cuál será la estrategia de producto terminado: producción para stock, bajo pedido o ambas?
- **OPEN QUESTION:** ¿Cómo se registrará, aprobará y reembolsará un gasto pagado por socios?
- **OPEN QUESTION:** ¿Qué reglas exactas aplican a promociones combinables, vigencias y descuentos manuales?
- **OPEN QUESTION:** ¿Cuál es la fuente y confiabilidad del inventario inicial y de costos históricos?

## Risks

- Intentar construir demasiados módulos simultáneamente.
- Reglas de negocio relevantes todavía desconocidas o no estandarizadas.
- Inventario inicial poco confiable y recetas sin estandarizar.
- Falta de costos históricos y variabilidad de precios de insumos.
- Dependencia de plataformas externas y cambios en sus integraciones.
- Diseñar automatizaciones irreversibles antes de validar el proceso manual real.

## Next Recommended Step

**Diseñar formalmente el MVP 1.** Para cada módulo del MVP 1 documentar: objetivo, actores, user stories, reglas de negocio, casos de uso, entidades, tablas, relaciones, endpoints, pantallas, validaciones y casos de prueba.

No comenzar a implementar todos los módulos inmediatamente. Elegir el primer módulo según dependencias y valor para el negocio.
