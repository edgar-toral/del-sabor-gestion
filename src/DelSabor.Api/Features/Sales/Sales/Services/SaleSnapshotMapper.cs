using DelSabor.Infrastructure.Persistence.Entities;

namespace DelSabor.Api.Features.Sales.Sales.Services;

// Las conversiones copian valores históricos sin consultar motores comerciales.
internal static class SaleSnapshotMapper
{
    public static VentaDetalle FromOrder(PedidoDetalle line) => new()
    {
        PedidoDetalleId = line.PedidoDetalleId, CotizacionDetalleId = line.CotizacionDetalleId,
        ProductoId = line.ProductoId, PrecioProductoId = line.PrecioProductoId, PromocionId = line.PromocionId,
        Descripcion = line.Descripcion, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioReferencia,
        PrecioUnitario = line.PrecioUnitario, ImporteBruto = line.ImporteBruto, DescuentoManual = line.DescuentoManual,
        DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.TotalLinea, MotivoAjustePrecio = line.MotivoAjustePrecio,
        Personalizacion = line.Personalizacion, Observaciones = line.Observaciones, Orden = line.Orden
    };
    public static VentaDetalle FromQuote(CotizacionDetalle line) => new()
    {
        CotizacionDetalleId = line.CotizacionDetalleId, PedidoDetalleId = null,
        ProductoId = line.ProductoId, PrecioProductoId = line.PrecioProductoId, PromocionId = line.PromocionId,
        Descripcion = line.Descripcion, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioReferencia,
        PrecioUnitario = line.PrecioUnitario, ImporteBruto = line.ImporteBruto, DescuentoManual = line.DescuentoManual,
        DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.TotalLinea, MotivoAjustePrecio = line.MotivoAjustePrecio,
        Personalizacion = line.Personalizacion, Observaciones = line.Observaciones, Orden = line.Orden
    };
}
