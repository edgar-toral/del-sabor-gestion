using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class MovimientoCaja
{
    public long MovimientoCajaId { get; set; }

    public long SesionCajaId { get; set; }

    public long? UsuarioId { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Monto { get; set; }

    public string? Concepto { get; set; }

    public string? ReferenciaTipo { get; set; }

    public long? ReferenciaId { get; set; }

    public string? Observaciones { get; set; }

    public virtual SesionCaja SesionCaja { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
