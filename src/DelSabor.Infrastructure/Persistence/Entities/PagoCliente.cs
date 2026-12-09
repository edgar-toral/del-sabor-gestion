using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PagoCliente
{
    public long PagoClienteId { get; set; }

    public long? ClienteId { get; set; }

    public long? PedidoId { get; set; }

    public long? VentaId { get; set; }

    public long MedioPagoId { get; set; }

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string TipoPago { get; set; } = null!;

    public string? Referencia { get; set; }

    public long? UsuarioId { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual MedioPago MedioPago { get; set; } = null!;

    public virtual Pedido? Pedido { get; set; }

    public virtual Usuario? Usuario { get; set; }

    public virtual Venta? Venta { get; set; }
}
