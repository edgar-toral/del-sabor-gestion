using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CotizacionDetalle
{
    public long CotizacionDetalleId { get; set; }

    public long CotizacionId { get; set; }

    public long? ProductoId { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public string? Personalizacion { get; set; }

    public virtual Cotizacion Cotizacion { get; set; } = null!;

    public virtual Producto? Producto { get; set; }
}
