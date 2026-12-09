using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Producto
{
    public long ProductoId { get; set; }

    public long CategoriaProductoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? TipoProducto { get; set; }

    public bool EsPersonalizable { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<PedidoDetalle> PedidoDetalle { get; set; } = new List<PedidoDetalle>();

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<PromocionProducto> PromocionProducto { get; set; } = new List<PromocionProducto>();

    public virtual ICollection<VentaDetalle> VentaDetalle { get; set; } = new List<VentaDetalle>();
}
