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

    public int? CantidadLleva { get; set; }

    public int? CantidadPaga { get; set; }

    public string? ReglaBeneficio { get; set; }

    public string? AgrupacionNxM { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int Prioridad { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<PedidoDetalle> PedidoDetalle { get; set; } = new List<PedidoDetalle>();

    public virtual ICollection<PromocionCanal> PromocionCanal { get; set; } = new List<PromocionCanal>();

    public virtual ICollection<PromocionCategoriaProducto> PromocionCategoriaProducto { get; set; } = new List<PromocionCategoriaProducto>();

    public virtual ICollection<PromocionDiaSemana> PromocionDiaSemana { get; set; } = new List<PromocionDiaSemana>();

    public virtual ICollection<PromocionProducto> PromocionProducto { get; set; } = new List<PromocionProducto>();

    public virtual ICollection<VentaDetalle> VentaDetalle { get; set; } = new List<VentaDetalle>();
}
