using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class ProductoPresentacion
{
    public long ProductoPresentacionId { get; set; }

    public long ProductoId { get; set; }

    public long InsumoId { get; set; }

    public long UnidadMedidaId { get; set; }

    public decimal Cantidad { get; set; }

    public bool Obligatorio { get; set; }

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
