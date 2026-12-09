# Productos, recetas, presentación y costos base

## Dependencias validadas

El esquema existente ya contiene `CategoriaProducto`, `Producto`, `Receta`, `ProductoReceta`, `RecetaIngrediente` y `ProductoPresentacion`, con sus claves foráneas hacia insumos y unidades. No se requiere una migración ni se crearán tablas duplicadas.

## Estrategia de costo inicial

La fuente de costo será `Insumo.CostoPromedio`. El costo se calcula al consultar y no se persiste como un valor manual. Una línea participa en el cálculo sólo si su unidad coincide con `Insumo.UnidadBaseId`; de otro modo se reporta como costo no disponible.

No existe una tabla de conversiones ni una clasificación de magnitudes en el esquema actual. Por ello no se implementan equivalencias implícitas como kg/g o L/ml: hacerlo por nombre de unidad sería frágil. `ConversionUnidad` permanece como decisión pendiente para una iteración posterior.

## Reglas de costo

- Costo de receta: suma de ingredientes con costo disponible.
- Costo de ingredientes por unidad: costo de receta / rendimiento.
- Costo de presentación por unidad: suma de los insumos de presentación.
- Costo directo estimado: ingredientes por unidad + presentación por unidad.
- Si falta el costo de cualquier insumo obligatorio o existe una unidad incompatible, el resultado se marca incompleto y se informa el insumo afectado; nunca se sustituye por cero.

## Open question

El escalamiento de pasteles por número de personas o tamaño no se implementa. Por ahora se modela mediante recetas y productos explícitos, junto con `FactorRendimiento`.
