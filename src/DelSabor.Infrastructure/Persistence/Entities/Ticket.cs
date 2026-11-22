using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Ticket
{
    public long TicketId { get; set; }

    public long VentaPOSId { get; set; }

    public string Folio { get; set; } = null!;

    public DateTime FechaEmision { get; set; }

    public int NumeroReimpresiones { get; set; }

    public bool Cancelado { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public virtual VentaPOS VentaPOS { get; set; } = null!;
}
