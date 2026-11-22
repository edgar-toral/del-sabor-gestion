using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class CategoriaInsumo
{
    public long CategoriaInsumoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<Insumo> Insumo { get; set; } = new List<Insumo>();
}
