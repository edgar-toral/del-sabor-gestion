using DelSabor.Api.Features.Sales.Sales.Dtos;
using DelSabor.Api.Features.Sales.Sales.Services;
using DelSabor.Infrastructure.Persistence;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.UnitTests;

public sealed class SaleQueryTests
{
    private static DelSaborDbContext Db() => new(new DbContextOptionsBuilder<DelSaborDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private static async Task Seed(DelSaborDbContext db)
    {
        db.Cliente.Add(new Cliente { ClienteId = 1, Nombre = "María", TipoCliente = "Particular", Activo = true });
        db.CanalVenta.AddRange(new CanalVenta { CanalVentaId = 1, Nombre = "Tienda", Activo = true }, new CanalVenta { CanalVentaId = 2, Nombre = "WhatsApp", Activo = true });
        db.Cotizacion.Add(new Cotizacion { CotizacionId = 1, Folio = "COT-2026-010", Estado = "Aceptada" });
        db.Pedido.Add(new Pedido { PedidoId = 1, Folio = "PED-2026-018", Estado = "Listo", CanalVentaId = 1, CotizacionId = 1 });
        db.MedioPago.Add(new MedioPago { MedioPagoId = 1, Nombre = "Efectivo", Tipo = "Efectivo", Activo = true });
        db.Venta.AddRange(new Venta { VentaId = 1, Folio = "VTA-2026-001", ClienteId = 1, PedidoId = 1, CotizacionId = 1, CanalVentaId = 1, TipoOrigen = "Pedido", Estado = "Registrada", Total = 1000, FechaVenta = new(2026, 12, 1), VentaDetalle = [new VentaDetalle { VentaDetalleId = 1, ProductoId = 1, Descripcion = "Brownie histórico", Cantidad = 1, PrecioUnitario = 35, TotalLinea = 30, DescuentoPromocion = 5 }, new VentaDetalle { VentaDetalleId = 2, ProductoId = 2, Descripcion = "Pastel", Cantidad = 1, PrecioUnitario = 100 }] }, new Venta { VentaId = 2, Folio = "VTA-2026-002", CanalVentaId = 2, TipoOrigen = "Directa", Estado = "Completada", Total = 1000, FechaVenta = new(2026, 12, 2) }, new Venta { VentaId = 3, Folio = "VTA-2026-003", CanalVentaId = 1, TipoOrigen = "Plataforma", Estado = "Cancelada", Total = 1000, FechaVenta = new(2026, 12, 3) });
        db.PagoCliente.AddRange(new PagoCliente { PagoClienteId = 1, VentaId = 1, PedidoId = 1, MedioPagoId = 1, TipoPago = "Anticipo", Monto = 300 }, new PagoCliente { PagoClienteId = 2, VentaId = 1, PedidoId = 1, MedioPagoId = 1, TipoPago = "Abono", Monto = 300 }, new PagoCliente { PagoClienteId = 3, VentaId = 2, MedioPagoId = 1, TipoPago = "Liquidacion", Monto = 1000 });
        await db.SaveChangesAsync();
    }
    [Fact] public async Task SummariesCountPaymentsOnceDespiteMultipleLines()
    {
        await using var db = Db(); await Seed(db); var result = await new SaleQueryService(db).List(new(), default);
        var partial = result.Items.Single(x => x.VentaId == 1); Assert.Equal(600, partial.TotalPagado); Assert.Equal(400, partial.Saldo); Assert.Equal("PagoParcial", partial.EstadoFinanciero); Assert.Equal("PED-2026-018", partial.PedidoFolio); Assert.Equal("COT-2026-010", partial.CotizacionFolio);
        var paid = result.Items.Single(x => x.VentaId == 2); Assert.Null(paid.Cliente); Assert.Equal("Pagado", paid.EstadoFinanciero); Assert.Equal(0, paid.Saldo);
        var unpaid = result.Items.Single(x => x.VentaId == 3); Assert.Equal("SinPago", unpaid.EstadoFinanciero); Assert.Equal(1000, unpaid.Saldo); Assert.Equal(3, result.Items.First().VentaId);
    }
    [Theory] [InlineData("VTA-2026-001")] [InlineData("PED-2026-018")] [InlineData("COT-2026-010")] [InlineData("María")]
    public async Task SearchMatchesFolioAndCustomer(string search)
    { await using var db = Db(); await Seed(db); var r = await new SaleQueryService(db).List(new() { Search = search }, default); Assert.Equal(1, Assert.Single(r.Items).VentaId); }
    [Fact] public async Task FiltersAndPaginationWork()
    {
        await using var db = Db(); await Seed(db); var s = new SaleQueryService(db);
        Assert.Equal(1, Assert.Single((await s.List(new() { Estado = "Registrada", EstadoFinanciero = "PagoParcial", Origen = "Pedido", CanalId = 1, ClienteId = 1, FechaDesde = new(2026, 12, 1), FechaHasta = new(2026, 12, 1) }, default)).Items).VentaId);
        Assert.Equal(2, Assert.Single((await s.List(new() { EstadoFinanciero = "Pagado", CanalId = 2 }, default)).Items).VentaId);
        Assert.Equal(3, Assert.Single((await s.List(new() { EstadoFinanciero = "SinPago", Origen = "Plataforma" }, default)).Items).VentaId);
        var page = await s.List(new() { Page = 2, PageSize = 1 }, default); Assert.Equal(3, page.TotalItems); Assert.Equal(2, Assert.Single(page.Items).VentaId);
    }
    [Fact] public async Task OverpaymentIsNotHiddenInBackend()
    { await using var db = Db(); await Seed(db); db.PagoCliente.Add(new PagoCliente { VentaId = 2, MedioPagoId = 1, TipoPago = "Abono", Monto = 20 }); await db.SaveChangesAsync(); var sale = (await new SaleQueryService(db).List(new(), default)).Items.Single(x => x.VentaId == 2); Assert.Equal(-20, sale.Saldo); Assert.Equal("Pagado", sale.EstadoFinanciero); }
    [Fact] public async Task DetailUsesHistoricalSaleLines()
    {
        await using var db = Db(); await Seed(db); db.Producto.Add(new Producto { ProductoId = 1, Nombre = "Nombre actual" }); db.PrecioProducto.Add(new PrecioProducto { PrecioProductoId = 1, ProductoId = 1, TipoPrecio = "Base", Precio = 50 }); db.Promocion.Add(new Promocion { PromocionId = 1, Nombre = "Cambiada", TipoPromocion = "Monto", Activa = false }); await db.SaveChangesAsync();
        var historical = await db.VentaDetalle.FindAsync(1L); historical!.PrecioReferencia = 50; historical.PromocionId = 1; historical.MotivoAjustePrecio = "Acuerdo"; await db.SaveChangesAsync();
        var detail = await new OrderToSaleService(db).Get(1, default); Assert.NotNull(detail); var line = detail.Items.Single(x => x.VentaDetalleId == 1); Assert.Equal("Brownie histórico", line.Descripcion); Assert.Equal(50, line.PrecioReferencia); Assert.Equal(35, line.PrecioUnitario); Assert.Equal(5, line.DescuentoPromocion); Assert.Equal("Acuerdo", line.MotivoAjustePrecio); Assert.Equal("Cambiada", line.PromocionNombreActual); Assert.Equal("PED-2026-018", detail.PedidoFolio); Assert.Equal("COT-2026-010", detail.CotizacionFolio); Assert.Equal(600, detail.ResumenPago.TotalPagado); Assert.Equal(2, detail.Pagos.Count);
    }
    [Fact] public async Task DetailReturnsPaymentMetadataInOrderAndPreservesBalance()
    {
        await using var db = Db(); await Seed(db); db.Usuario.Add(new Usuario { UsuarioId = 1, Nombre = "Ana" }); var sale = await db.Venta.FindAsync(1L); sale!.UsuarioId = 1; sale.Observaciones = "Entrega";
        var first = await db.PagoCliente.FindAsync(1L); first!.FechaPago = new(2026, 12, 1); first.UsuarioId = 1; first.Referencia = "TRX"; first.Observaciones = "Anticipo";
        var second = await db.PagoCliente.FindAsync(2L); second!.FechaPago = first.FechaPago; second.Monto = 200; await db.SaveChangesAsync();
        var detail = (await new OrderToSaleService(db).Get(1, default))!; Assert.Equal("Ana", detail.Usuario); Assert.Equal("Entrega", detail.Observaciones); Assert.Equal(500, detail.ResumenPago.TotalPagado); Assert.Equal(500, detail.SaldoReal); Assert.Equal("PagoParcial", detail.ResumenPago.EstadoFinanciero); Assert.Equal(new long[] { 2, 1 }, detail.Pagos.Select(x => x.PagoClienteId)); Assert.Equal("Ana", detail.Pagos[1].Usuario); Assert.Equal("TRX", detail.Pagos[1].Referencia); Assert.Equal("Anticipo", detail.Pagos[1].Observaciones);
    }
    [Fact] public async Task DetailWithoutPaymentsOrCustomerAndMissingSale()
    {
        await using var db = Db(); await Seed(db); var service = new OrderToSaleService(db); var detail = (await service.Get(3, default))!; Assert.Null(detail.Cliente); Assert.Empty(detail.Pagos); Assert.Equal(0, detail.ResumenPago.TotalPagado); Assert.Equal(1000, detail.SaldoReal); Assert.Equal("SinPago", detail.ResumenPago.EstadoFinanciero); Assert.Null(await service.Get(999, default));
        var direct = (await service.Get(2, default))!; Assert.Equal("Directa", direct.TipoOrigen); Assert.Null(direct.PedidoId); Assert.Null(direct.CotizacionId);
    }
}
