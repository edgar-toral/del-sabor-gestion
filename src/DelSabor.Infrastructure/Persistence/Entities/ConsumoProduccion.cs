using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class ConsumoProduccion
{
    public long ConsumoProduccionId { get; set; }

    public long OrdenProduccionId { get; set; }

    public long InsumoId { get; set; }

    public long? LoteInventarioId { get; set; }

    public decimal? CantidadEsperada { get; set; }

    public decimal CantidadReal { get; set; }

    public decimal? CostoUnitario { get; set; }

    public DateTime FechaConsumo { get; set; }

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual LoteInventario? LoteInventario { get; set; }

    public virtual OrdenProduccion OrdenProduccion { get; set; } = null!;
}
