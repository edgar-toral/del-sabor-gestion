using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class SesionCaja
{
    public long SesionCajaId { get; set; }

    public long CajaId { get; set; }

    public long UsuarioAperturaId { get; set; }

    public long? UsuarioCierreId { get; set; }

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal MontoInicial { get; set; }

    public decimal? EfectivoEsperado { get; set; }

    public decimal? EfectivoContado { get; set; }

    public decimal? Diferencia { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Caja Caja { get; set; } = null!;

    public virtual ICollection<MovimientoCaja> MovimientoCaja { get; set; } = new List<MovimientoCaja>();

    public virtual Usuario UsuarioApertura { get; set; } = null!;

    public virtual Usuario? UsuarioCierre { get; set; }

    public virtual ICollection<VentaPOS> VentaPOS { get; set; } = new List<VentaPOS>();
}
