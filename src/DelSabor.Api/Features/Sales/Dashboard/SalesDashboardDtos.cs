using System.ComponentModel.DataAnnotations;

namespace DelSabor.Api.Features.Sales.Dashboard;

public sealed class DashboardFilters : IValidatableObject
{
    public string Period { get; init; } = "hoy";
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Period is not ("hoy" or "ayer" or "7dias" or "mes" or "personalizado")) yield return new("Periodo inválido.");
        if (Period == "personalizado" && (!DateFrom.HasValue || !DateTo.HasValue || DateFrom > DateTo)) yield return new("Indica un rango de fechas válido.");
    }
}
public sealed record DashboardPeriod(DateOnly Desde, DateOnly Hasta);
public sealed record DashboardSales(int Cantidad, decimal Total, decimal Cobrado, decimal Saldo);
public sealed record DashboardFinancial(int SinPago, int Parcial, int Pagado);
public sealed record DashboardOrders(int Pendientes, int Hoy, int Atrasados, int Listos);
public sealed record DashboardQuotes(int Borradores, int Enviadas, int Aceptadas, int Expiradas, int PorVencer) { public int Abiertas => Borradores + Enviadas; }
public sealed record DashboardChannel(long CanalId, string Nombre, int Cantidad, decimal Total);
public sealed record DashboardOrigin(string Origen, int Cantidad);
public sealed record DashboardSale(long VentaId, string? Folio, string? Cliente, string Origen, string Canal, DateTime Fecha, decimal Total, decimal Pagado, decimal Saldo);
public sealed record DashboardOrder(long PedidoId, string? Folio, string? Cliente, DateTime? Entrega, string Estado, decimal Total);
public sealed record DashboardQuote(long CotizacionId, string? Folio, string? Cliente, string Estado, decimal Total, DateTime? Vigencia);
public sealed record SalesDashboard(DashboardPeriod Periodo, DashboardSales Ventas, DashboardFinancial Financiero, DashboardOrders Pedidos, DashboardQuotes Cotizaciones, List<DashboardChannel> Canales, List<DashboardOrigin> Origenes, List<DashboardSale> VentasRecientes, List<DashboardOrder> ProximosPedidos, List<DashboardQuote> CotizacionesRecientes);
