using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CategoriaGasto
{
    public long CategoriaGastoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<GastoNegocio> GastoNegocio { get; set; } = new List<GastoNegocio>();
}
