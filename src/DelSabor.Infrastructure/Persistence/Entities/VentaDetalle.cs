using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class VentaDetalle
{
    public long VentaDetalleId { get; set; }

    public long VentaId { get; set; }

    public long? PedidoDetalleId { get; set; }

    public long? CotizacionDetalleId { get; set; }

    public long ProductoId { get; set; }

    public long? PrecioProductoId { get; set; }

    public long? PromocionId { get; set; }

    public string? Descripcion { get; set; }

    public decimal Cantidad { get; set; }

    public decimal? PrecioReferencia { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal ImporteBruto { get; set; }

    public decimal DescuentoManual { get; set; }

    public decimal DescuentoPromocion { get; set; }

    public decimal TotalLinea { get; set; }

    public string? MotivoAjustePrecio { get; set; }

    public string? Personalizacion { get; set; }

    public string? Observaciones { get; set; }

    public int Orden { get; set; }

    public virtual CotizacionDetalle? CotizacionDetalle { get; set; }

    public virtual PedidoDetalle? PedidoDetalle { get; set; }

    public virtual PrecioProducto? PrecioProducto { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Promocion? Promocion { get; set; }

    public virtual Venta Venta { get; set; } = null!;
}
