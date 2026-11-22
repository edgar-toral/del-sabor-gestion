using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Promocion
{
    public long PromocionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string TipoPromocion { get; set; } = null!;

    public decimal? PorcentajeDescuento { get; set; }

    public decimal? MontoDescuento { get; set; }

    public decimal? PrecioFijo { get; set; }

    public int? CantidadCompra { get; set; }

    public int? CantidadRegalo { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<PromocionProducto> PromocionProducto { get; set; } = new List<PromocionProducto>();
}
