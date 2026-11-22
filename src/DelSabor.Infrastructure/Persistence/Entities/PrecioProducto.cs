using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PrecioProducto
{
    public long PrecioProductoId { get; set; }

    public long ProductoId { get; set; }

    public long? ClienteId { get; set; }

    public long? CanalVentaId { get; set; }

    public decimal? CantidadMinima { get; set; }

    public decimal Precio { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool Activo { get; set; }

    public virtual CanalVenta? CanalVenta { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Producto Producto { get; set; } = null!;
}
