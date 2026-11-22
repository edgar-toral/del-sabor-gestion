using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Usuario
{
    public long UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ICollection<Activo> ActivoNavigation { get; set; } = new List<Activo>();

    public virtual ICollection<Compra> Compra { get; set; } = new List<Compra>();

    public virtual ICollection<Cotizacion> Cotizacion { get; set; } = new List<Cotizacion>();

    public virtual CuentaSocio? CuentaSocio { get; set; }

    public virtual ICollection<GastoNegocio> GastoNegocio { get; set; } = new List<GastoNegocio>();

    public virtual ICollection<MedioPago> MedioPago { get; set; } = new List<MedioPago>();

    public virtual ICollection<MovimientoCaja> MovimientoCaja { get; set; } = new List<MovimientoCaja>();

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<OrdenProduccion> OrdenProduccion { get; set; } = new List<OrdenProduccion>();

    public virtual ICollection<Pago> Pago { get; set; } = new List<Pago>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<SeguimientoCliente> SeguimientoCliente { get; set; } = new List<SeguimientoCliente>();

    public virtual ICollection<SesionCaja> SesionCajaUsuarioApertura { get; set; } = new List<SesionCaja>();

    public virtual ICollection<SesionCaja> SesionCajaUsuarioCierre { get; set; } = new List<SesionCaja>();

    public virtual ICollection<TareaCampania> TareaCampania { get; set; } = new List<TareaCampania>();

    public virtual ICollection<VentaPOS> VentaPOS { get; set; } = new List<VentaPOS>();
}
