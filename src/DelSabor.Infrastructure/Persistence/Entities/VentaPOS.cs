using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class VentaPOS
{
    public long VentaPOSId { get; set; }

    public long SesionCajaId { get; set; }

    public long? ClienteId { get; set; }

    public long CanalVentaId { get; set; }

    public long? PedidoId { get; set; }

    public long UsuarioId { get; set; }

    public DateTime FechaVenta { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal Total { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual CanalVenta CanalVenta { get; set; } = null!;

    public virtual Cliente? Cliente { get; set; }

    public virtual Pedido? Pedido { get; set; }

    public virtual SesionCaja SesionCaja { get; set; } = null!;

    public virtual ICollection<Ticket> Ticket { get; set; } = new List<Ticket>();

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual ICollection<VentaPOSDetalle> VentaPOSDetalle { get; set; } = new List<VentaPOSDetalle>();

    public virtual ICollection<VentaPOSPago> VentaPOSPago { get; set; } = new List<VentaPOSPago>();
}
