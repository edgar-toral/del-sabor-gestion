# Catálogo básico de productos

El catálogo usa las tablas existentes `producto.CategoriaProducto` y `producto.Producto`. No guarda precios, costos ni inventario. Las pantallas están disponibles en `/productos` y `/productos/categorias`.

La API ofrece `GET` y `POST` en `/api/catalogos/categorias-producto` y `/api/erp/productos`, además de `GET`, `PUT` y `PATCH /{id}/estado` para cada recurso. El cambio de estado recibe `{ "activo": true }` o `{ "activo": false }` y conserva los registros. El listado de categorías admite `search` y `active`; el de productos admite `search`, `categoryId` y `active`.

El nombre de categoría es obligatorio y se compara sin distinguir mayúsculas. El índice único de la base protege duplicados según su intercalación; para asegurar esta regla también bajo solicitudes simultáneas, su intercalación debe ignorar mayúsculas. Los productos requieren nombre, categoría activa y uno de los tipos `Estandar`, `Personalizado`, `Postre`, `Cupcake`, `Complemento` u `Otro`. El esquema actual no impone un catálogo de tipos mediante una restricción SQL; esta lista se valida en la aplicación.

Una categoría inactiva permanece en el historial y no puede asignarse a productos. Para modificar un producto cuya categoría fue desactivada, primero selecciona una categoría activa. Las futuras operaciones comerciales deben consultar productos activos y volver a validar su estado en el backend.
