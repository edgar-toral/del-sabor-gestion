# MVP 1 — Catálogos, proveedores e insumos

## Orden de implementación validado

1. **UnidadMedida** no depende de otro catálogo y establece las unidades base y de presentación.
2. **CategoriaInsumo** no depende de otro módulo y clasifica los insumos.
3. **Proveedor** también es independiente: puede existir aunque todavía no venda un insumo registrado.
4. **Insumo** requiere una categoría y una unidad base activas.
5. **ProveedorInsumo** requiere proveedor, insumo y unidad de medida; permite asociar varias presentaciones del mismo proveedor para el mismo insumo.

## Esquema existente

Se usaron las tablas existentes `UnidadMedida`, `CategoriaInsumo`, `Proveedor`, `Insumo` y `ProveedorInsumo`; no se generó ninguna migración ni tabla nueva.

`ProveedorInsumo` no tiene una restricción única para el par proveedor–insumo. Esto es correcto para el requisito actual: un proveedor puede ofrecer el mismo insumo en distintas presentaciones, por ejemplo, paquetes de 50 y de 250 piezas.

`CostoPromedio` es de solo lectura en este MVP. Se muestra en el listado de insumos, pero no se captura ni actualiza manualmente; compras e inventario definirán su cálculo posteriormente.

## API

| Módulo | Base de ruta | Operaciones |
|---|---|---|
| Unidades | `/api/catalogos/unidades-medida` | Listar, detalle, crear, editar, activar/desactivar |
| Categorías | `/api/catalogos/categorias-insumo` | Listar, detalle, crear, editar, activar/desactivar |
| Proveedores | `/api/erp/proveedores` | Listar/buscar, detalle, crear, editar, activar/desactivar, insumos asociados |
| Insumos | `/api/erp/insumos` | Listar/buscar/filtrar, detalle, crear, editar, activar/desactivar, proveedores asociados |
| Proveedor–insumo | `/api/erp/proveedor-insumos` | Listar y filtrar, crear, editar, activar/desactivar |

Las validaciones se ejecutan en backend. Errores de conflicto, validación y recurso inexistente se devuelven como ProblemDetails con códigos 409, 400 y 404 respectivamente.

## Frontend

Rutas implementadas:

- `/catalogos/unidades-medida`
- `/catalogos/categorias-insumo`
- `/erp/proveedores`
- `/erp/insumos`
- `/erp/proveedor-insumos`

Todas usan una estructura común de listado, búsqueda, estado, formulario de alta/edición y activación/desactivación. La paleta usa rosa, crema y lavanda suaves con contraste suficiente.

## Next Dependencies

El siguiente grupo debe ser **Compras**, porque ya existen proveedores, insumos, unidades y la relación de presentación/precio de referencia. Una compra podrá originar detalles de compra y, después, lotes de insumo.

La secuencia recomendada es:

```text
Proveedores + Insumos + ProveedorInsumo
        ↓
Compras + CompraDetalle + CompraPago
        ↓
Lotes de inventario + movimientos + caducidades
        ↓
Recetas + productos + presentaciones
        ↓
Costos calculados y producción
```

No se recomienda iniciar recetas, productos o costos antes de compras e inventario: sus costos y disponibilidad dependen de lotes y movimientos reales.
