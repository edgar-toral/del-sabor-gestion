using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PedidoDetalle
{
    public long PedidoDetalleId { get; set; }

    public long PedidoId { get; set; }

    public long ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public string? Personalizacion { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<OrdenProduccion> OrdenProduccion { get; set; } = new List<OrdenProduccion>();

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
