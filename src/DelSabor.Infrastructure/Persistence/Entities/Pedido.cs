using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Pedido
{
    public long PedidoId { get; set; }

    public long? ClienteId { get; set; }

    public long? CotizacionId { get; set; }

    public long CanalVentaId { get; set; }

    public DateTime FechaPedido { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public string TipoPedido { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public long? UsuarioId { get; set; }

    public virtual CanalVenta CanalVenta { get; set; } = null!;

    public virtual Cliente? Cliente { get; set; }

    public virtual Cotizacion? Cotizacion { get; set; }

    public virtual ICollection<Degustacion> Degustacion { get; set; } = new List<Degustacion>();

    public virtual ICollection<Pago> Pago { get; set; } = new List<Pago>();

    public virtual ICollection<PedidoDetalle> PedidoDetalle { get; set; } = new List<PedidoDetalle>();

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<VentaPOS> VentaPOS { get; set; } = new List<VentaPOS>();
}
