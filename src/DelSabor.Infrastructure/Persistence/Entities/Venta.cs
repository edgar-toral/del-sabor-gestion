using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Venta
{
    public long VentaId { get; set; }

    public string? Folio { get; set; }

    public long? ClienteId { get; set; }

    public long? PedidoId { get; set; }

    public long? CotizacionId { get; set; }

    public long CanalVentaId { get; set; }

    public long? UsuarioId { get; set; }

    public string TipoOrigen { get; set; } = null!;

    public DateTime FechaVenta { get; set; }

    public string Estado { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal DescuentoManual { get; set; }

    public decimal DescuentoPromocion { get; set; }

    public decimal OtrosCargos { get; set; }

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual CanalVenta CanalVenta { get; set; } = null!;

    public virtual Cliente? Cliente { get; set; }

    public virtual Cotizacion? Cotizacion { get; set; }

    public virtual ICollection<PagoCliente> PagoCliente { get; set; } = new List<PagoCliente>();

    public virtual Pedido? Pedido { get; set; }

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<VentaDetalle> VentaDetalle { get; set; } = new List<VentaDetalle>();
}
