using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class ProductoCanal
{
    public long ProductoCanalId { get; set; }

    public long ProductoId { get; set; }

    public long CanalVentaId { get; set; }

    public bool Disponible { get; set; }

    public virtual CanalVenta CanalVenta { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
