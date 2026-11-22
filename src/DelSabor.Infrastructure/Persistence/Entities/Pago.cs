using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Pago
{
    public long PagoId { get; set; }

    public long PedidoId { get; set; }

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string MetodoPago { get; set; } = null!;

    public string TipoPago { get; set; } = null!;

    public string? Referencia { get; set; }

    public long? UsuarioId { get; set; }

    public string? Observaciones { get; set; }

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
