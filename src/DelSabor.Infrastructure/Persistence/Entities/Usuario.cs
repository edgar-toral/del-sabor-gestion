using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Usuario
{
    public long UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Email { get; set; }

    public string? Rol { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ICollection<Cotizacion> Cotizacion { get; set; } = new List<Cotizacion>();

    public virtual ICollection<MedioPago> MedioPago { get; set; } = new List<MedioPago>();

    public virtual ICollection<PagoCliente> PagoCliente { get; set; } = new List<PagoCliente>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
