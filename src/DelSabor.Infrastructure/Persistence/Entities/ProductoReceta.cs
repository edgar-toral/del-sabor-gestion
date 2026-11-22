using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class ProductoReceta
{
    public long ProductoRecetaId { get; set; }

    public long ProductoId { get; set; }

    public long RecetaId { get; set; }

    public decimal FactorRendimiento { get; set; }

    public bool EsPrincipal { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Receta Receta { get; set; } = null!;
}
