using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class VentaPOSPago
{
    public long VentaPOSPagoId { get; set; }

    public long VentaPOSId { get; set; }

    public long MedioPagoId { get; set; }

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string? Referencia { get; set; }

    public virtual MedioPago MedioPago { get; set; } = null!;

    public virtual VentaPOS VentaPOS { get; set; } = null!;
}
