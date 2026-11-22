using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Cotizacion
{
    public long CotizacionId { get; set; }

    public long ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    public DateOnly? VigenciaHasta { get; set; }

    public DateTime? FechaEvento { get; set; }

    public string? TipoEvento { get; set; }

    public string Estado { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public long? UsuarioId { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<CotizacionDetalle> CotizacionDetalle { get; set; } = new List<CotizacionDetalle>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<SeguimientoCliente> SeguimientoCliente { get; set; } = new List<SeguimientoCliente>();

    public virtual Usuario? Usuario { get; set; }
}
