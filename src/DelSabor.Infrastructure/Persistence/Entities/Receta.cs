using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Receta
{
    public long RecetaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal RendimientoCantidad { get; set; }

    public string UnidadRendimiento { get; set; } = null!;

    public int? TiempoPreparacionMin { get; set; }

    public int Version { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<OrdenProduccion> OrdenProduccion { get; set; } = new List<OrdenProduccion>();

    public virtual ICollection<ProductoReceta> ProductoReceta { get; set; } = new List<ProductoReceta>();

    public virtual ICollection<RecetaIngrediente> RecetaIngrediente { get; set; } = new List<RecetaIngrediente>();
}
