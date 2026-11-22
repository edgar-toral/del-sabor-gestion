using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Cliente
{
    public long ClienteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string TipoCliente { get; set; } = null!;

    public string? RFC { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public string? Notas { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Cotizacion> Cotizacion { get; set; } = new List<Cotizacion>();

    public virtual ICollection<Degustacion> Degustacion { get; set; } = new List<Degustacion>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<SeguimientoCliente> SeguimientoCliente { get; set; } = new List<SeguimientoCliente>();

    public virtual ICollection<VentaPOS> VentaPOS { get; set; } = new List<VentaPOS>();
}
