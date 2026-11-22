using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class LoteInventario
{
    public long LoteInventarioId { get; set; }

    public long InsumoId { get; set; }

    public long? CompraDetalleId { get; set; }

    public string? CodigoLote { get; set; }

    public DateTime FechaEntrada { get; set; }

    public DateOnly? FechaCaducidad { get; set; }

    public decimal CantidadInicial { get; set; }

    public decimal CantidadDisponible { get; set; }

    public decimal CostoUnitario { get; set; }

    public bool Activo { get; set; }

    public decimal CantidadReservada { get; set; }

    public DateOnly? FechaFabricacion { get; set; }

    public string? Observaciones { get; set; }

    public virtual CompraDetalle? CompraDetalle { get; set; }

    public virtual ICollection<ConsumoProduccion> ConsumoProduccion { get; set; } = new List<ConsumoProduccion>();

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();
}
