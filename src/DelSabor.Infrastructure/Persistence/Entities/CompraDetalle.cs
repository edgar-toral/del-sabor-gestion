using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CompraDetalle
{
    public long CompraDetalleId { get; set; }

    public long CompraId { get; set; }

    public long? InsumoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public string? Descripcion { get; set; }

    public string TipoDetalle { get; set; } = null!;

    public virtual Compra Compra { get; set; } = null!;

    public virtual Insumo? Insumo { get; set; }

    public virtual ICollection<LoteInventario> LoteInventario { get; set; } = new List<LoteInventario>();
}
