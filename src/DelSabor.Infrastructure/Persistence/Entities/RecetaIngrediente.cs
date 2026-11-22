using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class RecetaIngrediente
{
    public long RecetaIngredienteId { get; set; }

    public long RecetaId { get; set; }

    public long InsumoId { get; set; }

    public long UnidadMedidaId { get; set; }

    public decimal Cantidad { get; set; }

    public bool EsOpcional { get; set; }

    public string? Observaciones { get; set; }

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual Receta Receta { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
