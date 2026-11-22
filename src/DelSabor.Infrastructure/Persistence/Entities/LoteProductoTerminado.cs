using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class LoteProductoTerminado
{
    public long LoteProductoTerminadoId { get; set; }

    public long ProductoId { get; set; }

    public long? OrdenProduccionId { get; set; }

    public DateTime FechaProduccion { get; set; }

    public DateOnly? FechaCaducidad { get; set; }

    public decimal CantidadInicial { get; set; }

    public decimal CantidadDisponible { get; set; }

    public decimal? CostoUnitario { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<MovimientoProductoTerminado> MovimientoProductoTerminado { get; set; } = new List<MovimientoProductoTerminado>();

    public virtual OrdenProduccion? OrdenProduccion { get; set; }

    public virtual Producto Producto { get; set; } = null!;
}
