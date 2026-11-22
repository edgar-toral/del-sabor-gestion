using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class SeguimientoCliente
{
    public long SeguimientoClienteId { get; set; }

    public long ClienteId { get; set; }

    public long? CotizacionId { get; set; }

    public long? UsuarioId { get; set; }

    public string Tipo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public DateTime? FechaProximoSeguimiento { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool Completado { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Cotizacion? Cotizacion { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
