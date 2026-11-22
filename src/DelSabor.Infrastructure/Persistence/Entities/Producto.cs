using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Producto
{
    public long ProductoId { get; set; }

    public long CategoriaProductoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string TipoProducto { get; set; } = null!;

    public bool EsPersonalizable { get; set; }

    public int? TiempoPreparacionMin { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ICollection<CampaniaProducto> CampaniaProducto { get; set; } = new List<CampaniaProducto>();

    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<LoteProductoTerminado> LoteProductoTerminado { get; set; } = new List<LoteProductoTerminado>();

    public virtual ICollection<MovimientoProductoTerminado> MovimientoProductoTerminado { get; set; } = new List<MovimientoProductoTerminado>();

    public virtual ICollection<OrdenProduccion> OrdenProduccion { get; set; } = new List<OrdenProduccion>();

    public virtual ICollection<PedidoDetalle> PedidoDetalle { get; set; } = new List<PedidoDetalle>();

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<ProductoCanal> ProductoCanal { get; set; } = new List<ProductoCanal>();

    public virtual ICollection<ProductoPresentacion> ProductoPresentacion { get; set; } = new List<ProductoPresentacion>();

    public virtual ICollection<ProductoReceta> ProductoReceta { get; set; } = new List<ProductoReceta>();

    public virtual ICollection<PromocionProducto> PromocionProducto { get; set; } = new List<PromocionProducto>();

    public virtual ICollection<VentaPOSDetalle> VentaPOSDetalle { get; set; } = new List<VentaPOSDetalle>();
}
