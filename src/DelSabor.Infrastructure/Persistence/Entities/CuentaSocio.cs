using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CuentaSocio
{
    public long CuentaSocioId { get; set; }

    public long UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<MovimientoCuentaSocio> MovimientoCuentaSocio { get; set; } = new List<MovimientoCuentaSocio>();

    public virtual Usuario Usuario { get; set; } = null!;
}
