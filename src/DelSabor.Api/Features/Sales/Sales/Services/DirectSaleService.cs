using System.ComponentModel.DataAnnotations;
using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Api.Features.Sales.Sales.Services;

public sealed class DirectSaleService(DelSaborDbContext db, CommercialCartService carts)
{
    public async Task<(SaleCreated? Sale, string? Error)> Create(CreateDirectSaleRequest request, CancellationToken ct)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true)) return (null, string.Join(" ", errors.Select(x => x.ErrorMessage)));
        decimal? platformRate = null;
        if (request.TipoOrigen == "Plataforma")
        {
            var channel = await db.CanalVenta.AsNoTracking().SingleOrDefaultAsync(x => x.CanalVentaId == request.Carrito!.CanalVentaId && x.Activo, ct);
            if (channel is null || !PlatformChannelService.IsPlatform(channel.Nombre)) return (null, "Selecciona un canal de plataforma activo reconocido.");
            platformRate = channel.ComisionPorcentaje;
        }
        var cart = await carts.Calculate(request.Carrito!, ct);
        if (!cart.EsValido) return (null, string.Join(" ", cart.Errores.Concat(cart.Items.SelectMany(x => x.Errores))));
        if (cart.Items.Any(x => x.Promociones.Count > 1)) return (null, "Una línea tiene varias promociones y la base de datos admite una por línea. Divide el producto en líneas separadas y vuelve a calcular.");
        await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var sale = new Venta { ClienteId = cart.ClienteId, PedidoId = null, CotizacionId = null, CanalVentaId = cart.CanalVentaId!.Value, TipoOrigen = request.TipoOrigen, FechaVenta = cart.Fecha.ToDateTime(TimeOnly.MinValue), Estado = "Registrada", Subtotal = cart.Subtotal, DescuentoManual = cart.DescuentoManual, DescuentoPromocion = cart.DescuentoPromocion, OtrosCargos = cart.OtrosCargos, Total = cart.Total, Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim(), FechaCreacion = DateTime.UtcNow };
        foreach (var (line, index) in cart.Items.Select((value, index) => (value, index)))
            sale.VentaDetalle.Add(new VentaDetalle { PedidoDetalleId = null, CotizacionDetalleId = null, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioReglaId, PromocionId = line.Promociones.SingleOrDefault()?.PromocionId, Descripcion = line.Producto, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioSugerido, PrecioUnitario = line.PrecioUnitario!.Value, ImporteBruto = line.ImporteBruto!.Value, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.ImporteNeto!.Value, MotivoAjustePrecio = line.EsPrecioManual ? line.MotivoPrecio : null, Personalizacion = line.Personalizacion, Observaciones = line.Notas, Orden = index + 1 });
        db.Venta.Add(sale); await db.SaveChangesAsync(ct);
        if (transaction is not null) await transaction.CommitAsync(ct);
        return (new SaleCreated(sale.VentaId, sale.Folio, sale.Estado, sale.Total, OrderPaymentSummary.Calculate(sale.Total, 0)) { EstimacionPlataforma = sale.TipoOrigen == "Plataforma" ? PlatformEstimate.Calculate(sale.Total, platformRate) : null }, null);
    }
}
