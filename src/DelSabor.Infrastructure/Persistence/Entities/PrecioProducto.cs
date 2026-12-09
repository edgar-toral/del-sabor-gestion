using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PrecioProducto
{
    public long PrecioProductoId { get; set; }

    public long ProductoId { get; set; }

    public long? ClienteId { get; set; }

    public long? CanalVentaId { get; set; }

    public string TipoPrecio { get; set; } = null!;

    public decimal? CantidadMinima { get; set; }

    public decimal? CantidadMaxima { get; set; }

    public decimal Precio { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public int Prioridad { get; set; }

    public string? Motivo { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual CanalVenta? CanalVenta { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<PedidoDetalle> PedidoDetalle { get; set; } = new List<PedidoDetalle>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual ICollection<VentaDetalle> VentaDetalle { get; set; } = new List<VentaDetalle>();
}
