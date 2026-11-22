using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PromocionProducto
{
    public long PromocionProductoId { get; set; }

    public long PromocionId { get; set; }

    public long ProductoId { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Promocion Promocion { get; set; } = null!;
}
