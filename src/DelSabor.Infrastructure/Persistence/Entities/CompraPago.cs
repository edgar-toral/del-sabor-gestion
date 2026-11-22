using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CompraPago
{
    public long CompraPagoId { get; set; }

    public long CompraId { get; set; }

    public long MedioPagoId { get; set; }

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public bool EsMSI { get; set; }

    public int? NumeroMeses { get; set; }

    public string? Referencia { get; set; }

    public string? Observaciones { get; set; }

    public virtual Compra Compra { get; set; } = null!;

    public virtual MedioPago MedioPago { get; set; } = null!;
}
