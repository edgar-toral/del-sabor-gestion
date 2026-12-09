using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Cotizacion
{
    public long CotizacionId { get; set; }

    public string? Folio { get; set; }

    public long? ClienteId { get; set; }

    public long? CanalVentaId { get; set; }

    public long? UsuarioId { get; set; }

    public DateTime FechaCotizacion { get; set; }

    public DateTime? VigenciaHasta { get; set; }

    public DateTime? FechaEvento { get; set; }

    public string? TipoEvento { get; set; }

    public string Estado { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal DescuentoManual { get; set; }

    public decimal DescuentoPromocion { get; set; }

    public decimal OtrosCargos { get; set; }

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual CanalVenta? CanalVenta { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
