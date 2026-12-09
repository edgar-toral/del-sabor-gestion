using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PromocionCategoriaProducto
{
    public long PromocionCategoriaProductoId { get; set; }

    public long PromocionId { get; set; }

    public long CategoriaProductoId { get; set; }

    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    public virtual Promocion Promocion { get; set; } = null!;
}
