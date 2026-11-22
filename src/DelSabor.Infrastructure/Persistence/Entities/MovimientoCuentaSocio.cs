using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class MovimientoCuentaSocio
{
    public long MovimientoCuentaSocioId { get; set; }

    public long CuentaSocioId { get; set; }

    public long? CompraId { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Monto { get; set; }

    public string? Descripcion { get; set; }

    public string? Referencia { get; set; }

    public virtual Compra? Compra { get; set; }

    public virtual CuentaSocio CuentaSocio { get; set; } = null!;
}
