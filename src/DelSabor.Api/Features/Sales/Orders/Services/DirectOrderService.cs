using DelSabor.Api.Features.Sales.Cart.Services;
using DelSabor.Api.Features.Sales.Orders.Dtos;
using DelSabor.Api.Features.Sales.Pricing.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DelSabor.Api.Features.Sales.Folios;

namespace DelSabor.Api.Features.Sales.Orders.Services;

public sealed class DirectOrderService(DelSaborDbContext db, CommercialCartService carts, IFolioService folios)
{
    public async Task<(OrderSummary? Order, string? Error)> Create(CreateDirectOrderRequest request, Guid key, CancellationToken ct)
    {
        if (request.Carrito is null || !request.FechaEntrega.HasValue || key == Guid.Empty) return (null, "Indica el carrito, la fecha de entrega y una clave de solicitud válida.");
        var existing = await Existing(key, ct);
        if (existing is not null) return (existing, null);
        var result = await carts.Calculate(request.Carrito, ct);
        if (!result.EsValido) return (null, string.Join(" ", result.Errores.Concat(result.Items.SelectMany(x => x.Errores))));
        if (result.Items.Any(x => x.Promociones.Count > 1)) return (null, "Una línea tiene varias promociones y la base de datos admite una por línea. Divide el producto en líneas separadas y vuelve a calcular.");
        try
        {
            await using var transaction = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
            var folio = await folios.GenerateAsync("PED", ct);
            if (string.IsNullOrWhiteSpace(folio)) throw new InvalidOperationException("No se recibió un folio de pedido válido.");
            var order = new Pedido { Folio = folio, IdempotencyKey = key, ClienteId = result.ClienteId, CotizacionId = null, CanalVentaId = result.CanalVentaId!.Value, FechaPedido = PricingService.Today().ToDateTime(TimeOnly.MinValue), FechaEntrega = request.FechaEntrega, Estado = "Pendiente", Subtotal = result.Subtotal, DescuentoManual = result.DescuentoManual, DescuentoPromocion = result.DescuentoPromocion, OtrosCargos = result.OtrosCargos, Total = result.Total, Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim(), FechaCreacion = DateTime.UtcNow };
            foreach (var (line, index) in result.Items.Select((value, index) => (value, index)))
                order.PedidoDetalle.Add(new PedidoDetalle { CotizacionDetalleId = null, ProductoId = line.ProductoId, PrecioProductoId = line.PrecioReglaId, PromocionId = line.Promociones.SingleOrDefault()?.PromocionId, Descripcion = line.Producto, Cantidad = line.Cantidad, PrecioReferencia = line.PrecioSugerido, PrecioUnitario = line.PrecioUnitario!.Value, ImporteBruto = line.ImporteBruto!.Value, DescuentoManual = line.DescuentoManual, DescuentoPromocion = line.DescuentoPromocion, TotalLinea = line.ImporteNeto!.Value, MotivoAjustePrecio = line.EsPrecioManual ? line.MotivoPrecio : null, Personalizacion = line.Personalizacion, Observaciones = line.Notas, Orden = index + 1 });
            db.Pedido.Add(order);
            await db.SaveChangesAsync(ct);
            if (transaction is not null) await transaction.CommitAsync(ct);
            return (new(order.PedidoId, order.Folio, order.Estado, order.Total), null);
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            db.ChangeTracker.Clear();
            existing = await Existing(key, ct);
            if (existing is not null) return (existing, null);
            throw;
        }
    }
    private Task<OrderSummary?> Existing(Guid key, CancellationToken ct)
    {
        // Compatibilidad de lectura con pedidos directos previos al campo IdempotencyKey.
        var legacyFolio = $"PED-{key:N}";
        return db.Pedido.AsNoTracking().Where(x => x.IdempotencyKey == key || x.IdempotencyKey == null && x.CotizacionId == null && x.Folio == legacyFolio).Select(x => new OrderSummary(x.PedidoId, x.Folio, x.Estado, x.Total)).FirstOrDefaultAsync(ct);
    }
}
