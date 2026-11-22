using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class MovimientoInventario
{
    public long MovimientoInventarioId { get; set; }

    public long InsumoId { get; set; }

    public long? LoteInventarioId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal? CostoUnitario { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string? ReferenciaTipo { get; set; }

    public long? ReferenciaId { get; set; }

    public long? UsuarioId { get; set; }

    public string? Observaciones { get; set; }

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual LoteInventario? LoteInventario { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
