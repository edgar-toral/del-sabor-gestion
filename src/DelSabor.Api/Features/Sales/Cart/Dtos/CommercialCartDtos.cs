using DelSabor.Api.Features.Sales.Promotions.Dtos;

namespace DelSabor.Api.Features.Sales.Cart.Dtos;

public sealed class CartRequest
{
    public long? ClienteId { get; init; }
    public long? CanalVentaId { get; init; }
    public DateOnly? Fecha { get; init; }
    public List<CartItemRequest?>? Items { get; init; }
}
public sealed class CartItemRequest
{
    public long ProductoId { get; init; }
    public int Cantidad { get; init; }
    public bool EsPrecioManual { get; init; }
    public decimal? PrecioUnitario { get; init; }
    public string? MotivoPrecio { get; init; }
    public decimal DescuentoManual { get; init; }
    public string? MotivoDescuento { get; init; }
    public string? Personalizacion { get; init; }
    public string? Notas { get; init; }
}
public sealed record CartLine(long ProductoId, string? Producto, long? CategoriaId, int Cantidad, decimal? PrecioSugerido, decimal? PrecioUnitario, long? PrecioReglaId, string? TipoPrecio, bool EsPrecioManual, string? MotivoPrecio, decimal? ImporteBruto, decimal DescuentoPromocion, decimal DescuentoManual, string? MotivoDescuento, decimal? ImporteNeto, List<AppliedPromotion> Promociones, string? Personalizacion, string? Notas, List<string> Errores);
public sealed record CartResponse(long? ClienteId, long? CanalVentaId, DateOnly Fecha, bool EsValido, bool TotalesCompletos, List<string> Errores, decimal Subtotal, decimal DescuentoPromocion, decimal DescuentoManual, decimal OtrosCargos, decimal Total, List<CartLine> Items);
public sealed record CartOption(long Id, string Nombre);
public sealed record CartProductOption(long Id, string Nombre, long CategoriaId, string Categoria);
public sealed record CartOptions(List<CartProductOption> Productos, List<CartOption> Clientes, List<CartOption> Canales);
