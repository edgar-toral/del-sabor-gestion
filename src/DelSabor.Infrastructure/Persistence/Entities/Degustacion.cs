using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Degustacion
{
    public long DegustacionId { get; set; }

    public long PedidoId { get; set; }

    public long ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? CostoReal { get; set; }

    public bool Cobrado { get; set; }

    public string Resultado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Pedido Pedido { get; set; } = null!;
}
