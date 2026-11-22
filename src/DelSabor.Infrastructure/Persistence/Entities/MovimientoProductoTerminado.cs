using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class MovimientoProductoTerminado
{
    public long MovimientoProductoTerminadoId { get; set; }

    public long ProductoId { get; set; }

    public long? LoteProductoTerminadoId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string? ReferenciaTipo { get; set; }

    public long? ReferenciaId { get; set; }

    public string? Observaciones { get; set; }

    public virtual LoteProductoTerminado? LoteProductoTerminado { get; set; }

    public virtual Producto Producto { get; set; } = null!;
}
