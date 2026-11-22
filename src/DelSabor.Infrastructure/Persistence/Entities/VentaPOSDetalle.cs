using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class VentaPOSDetalle
{
    public long VentaPOSDetalleId { get; set; }

    public long VentaPOSId { get; set; }

    public long ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual VentaPOS VentaPOS { get; set; } = null!;
}
