# Administración de promociones

La pantalla `/ventas/promociones` administra la configuración en `venta.Promocion`, `venta.PromocionProducto`, `venta.PromocionCategoriaProducto` y `venta.PromocionCanal`. No calcula ni aplica descuentos.

La API ofrece `GET` y `POST /api/ventas/promociones`, `GET` y `PUT /api/ventas/promociones/{id}`, `PATCH /api/ventas/promociones/{id}/estado` con `{ "activa": true|false }`, y `GET /api/ventas/promociones/opciones`. El listado admite `search`, `tipo`, `estado`, `canalId` y `categoriaId`. El filtro por canal incluye las promociones disponibles en todos los canales.

Se exige al menos un producto o categoría; un alcance de productos y categorías se interpreta como su unión. Sin canales asociados la promoción está disponible para todos los canales. Se pueden conservar referencias inactivas ya asociadas al editar, pero no agregar referencias inactivas. La promoción y sus vínculos se guardan con un único `SaveChanges`, transaccional en SQL Server.

Las solicitudes deben incluir `diasSemana`: una lista vacía significa que la promoción no aplica ningún día; una lista con valores únicos de 1 a 7 indica los días permitidos de lunes a domingo. Para todos los días se guardan explícitamente los siete valores. Las promociones nuevas tienen los siete días seleccionados por defecto. Al editar, la lista representa el estado final y se guarda junto con los demás cambios. El listado y el detalle devuelven los días ordenados. El estado «Vigente» del listado describe únicamente la fecha; una promoción vigente puede no aplicar en un día concreto.

La nueva interpretación también afecta a promociones existentes sin filas en `PromocionDiaSemana`: ya no aplican ningún día. No se modifican automáticamente los datos existentes; deben revisarse y asignarse días explícitos si corresponde.

`PromotionTemporalEligibility.IsApplicableOnDate` evalúa estado activo, vigencia inclusiva y días para una `DateOnly` comercial explícita; la navegación `PromocionDiaSemana` debe estar cargada. Para evaluar el día actual se usa `PricingService.Today()`, que obtiene la fecha de Ciudad de México. El helper solo comprueba el tiempo y no aplica descuentos.

Tipos: `Porcentaje`, `MontoFijo`, `PrecioFijo` y `NxM`. Para `NxM` se validan las cantidades, la agrupación y la regla de beneficio; la regla `PrecioFijo` requiere además el importe `precioFijo`. La vigencia se interpreta por día calendario inclusivo en la zona de Ciudad de México; una promoción nueva se crea activa y puede desactivarse sin eliminarla.

## Semántica de NxM con beneficio PrecioFijo

En cada grupo completo de `CantidadLleva` unidades elegibles, `CantidadPaga` unidades mantienen su precio previo a la promoción y las `CantidadLleva - CantidadPaga` unidades restantes reciben el beneficio. El importe `PrecioFijo` es **por cada unidad beneficiada**, no por el grupo completo ni un monto de descuento. Para elegir las unidades beneficiadas se toman las de menor precio previo; si hay empate, se conserva el orden de las unidades en la operación. La agrupación elegida determina si las unidades pueden ser de distintos productos elegibles o deben ser del mismo producto.

El importe cobrado por cada unidad beneficiada será el menor entre su precio previo y el precio fijo configurado: la promoción no incrementa el precio. Un precio fijo de cero hace gratuita esa unidad. Por ejemplo, en una promoción 2x1 con precio fijo de $10 y unidades de $35 y $50, la unidad de $35 queda en $10 y la de $50 conserva su precio; el total del grupo es $60. Si el precio fijo fuera $40, la unidad de $35 conservaría $35 y el total sería $85. Las unidades que no completen un grupo conservan su precio previo.

Con precio fijo mayor que cero, «2x1» describe que una unidad conserva precio normal y otra recibe un precio especial; no significa que la segunda sea gratuita. Esta regla define el comportamiento esperado para el futuro motor: la administración actual solo guarda y valida la configuración, sin calcularla ni aplicarla.
# Evaluación de promociones

`POST /api/ventas/promociones/evaluar` recibe `clienteId`, `canalVentaId`, `fecha` e `items` con `productoId`, `cantidad` entera y `precioUnitario` previamente resuelto. Si se omite fecha se usa el día de Ciudad de México. Cliente queda disponible para integración futura; el modelo actual no tiene restricciones por cliente. Se aceptan productos activos, hasta 10 000 unidades y precios con dos decimales. La respuesta desglosa importes y promociones por línea y por evaluación; no modifica datos.

Se evalúan promociones activas y vigentes con los días configurados: cero días significa ningún día. Sin canales significa todos; producto y categoría se combinan con OR. Se ordena por prioridad ascendente y, en empate, por PromocionId descendente. No se apilan: un grupo NxM completo consume también sus unidades pagadas, y los sobrantes quedan disponibles para otras promociones. Un beneficio sin descuento no consume unidades, salvo las que pertenecen a un grupo NxM completo. El monto fijo se distribuye una sola vez en orden de entrada sobre unidades elegibles hasta agotarse; una unidad parcialmente descontada queda consumida. El porcentaje se redondea por unidad a centavos, con mitades alejadas de cero.

NxM ordena los precios de mayor a menor y forma grupos completos consecutivos; las unidades de menor precio reciben el beneficio, con desempate por orden de entrada. `MismoProducto` separa grupos por producto. `MismoPrecio` requiere precios unitarios idénticos, además de respetar la agrupación elegida. `PrecioFijo` es el precio máximo por unidad beneficiada, nunca aumenta el precio. No se mezclan unidades ya consumidas por una promoción anterior.
