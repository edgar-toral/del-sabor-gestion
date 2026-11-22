using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CampaniaProducto
{
    public long CampaniaProductoId { get; set; }

    public long CampaniaId { get; set; }

    public long ProductoId { get; set; }

    public virtual Campania Campania { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
