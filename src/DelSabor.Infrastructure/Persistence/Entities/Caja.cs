using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Caja
{
    public long CajaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<SesionCaja> SesionCaja { get; set; } = new List<SesionCaja>();
}
