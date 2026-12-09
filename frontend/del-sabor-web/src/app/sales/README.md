# Ventas

Estructura inicial del módulo para Angular 21. Las futuras páginas y componentes serán standalone, como los componentes actuales; no se requiere un NgModule.

- `pages/`: páginas por área: canales, precios, promociones, cotizaciones, pedidos, venta directa e historial.
- `components/`: componentes compartidos dentro del módulo.
- `services/`: servicios de acceso a la API y lógica compartida del módulo.
- `models/`: contratos y modelos compartidos del módulo.

La ruta `/ventas` muestra una página inicial sin datos reales; las demás áreas aún no tienen rutas ni llamadas a la API. Los contratos particulares de un área pueden permanecer junto a su página cuando no sean compartidos.

`SalesChannel` recoge los datos básicos del canal usando los nombres de la entidad actual. Es un modelo inicial, no un contrato de API definitivo; se ajustará cuando se implemente el endpoint.

## Consumo de API

- Crear servicios por área cuando exista una pantalla y un endpoint que los necesiten: por ejemplo, `SalesChannelService` para canales y `QuoteService` para cotizaciones. Evitar un servicio general para todo Ventas.
- Utilizar el `HttpClient` ya configurado en `app.config.ts`, con servicios `@Injectable({ providedIn: 'root' })` y rutas relativas bajo `/api/ventas`. El proxy de desarrollo existente dirige `/api` al backend.
- Tipar solicitudes y respuestas según los contratos reales del endpoint, evitando `any`; devolver los observables de `HttpClient` para que la pantalla gestione carga y errores.
- Añadir métodos y modelos solo al implementar operaciones concretas. No asumir que las rutas previstas ya están disponibles ni ocultar errores con respuestas simuladas.

Actualmente no se necesita ningún servicio de Ventas: la página inicial no consume datos y la API del módulo aún no expone endpoints. Las rutas previstas están documentadas en `src/DelSabor.Api/Features/Sales/README.md`.

## Estados y errores

Las páginas existentes gestionan carga y errores en cada componente; actualmente no hay un interceptor compartido de errores. Cuando una pantalla de Ventas consuma datos, debe indicar cuándo carga o guarda, restablecer ese estado tanto en éxito como en error y evitar envíos duplicados. Los servicios deben propagar los errores HTTP a la pantalla.

Mostrar mensajes comprensibles junto al formulario o la operación. Para respuestas de validación, asociar los errores por campo cuando estén disponibles; para errores esperados, usar el mensaje de `ProblemDetails` si es apropiado. Ante errores inesperados o de conexión, mostrar un mensaje genérico y no exponer detalles técnicos del servidor. La pantalla inicial no necesita estados de carga porque no realiza solicitudes.
