using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CanalVenta
{
    public long CanalVentaId { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal? ComisionPorcentaje { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<ProductoCanal> ProductoCanal { get; set; } = new List<ProductoCanal>();

    public virtual ICollection<VentaPOS> VentaPOS { get; set; } = new List<VentaPOS>();
}
