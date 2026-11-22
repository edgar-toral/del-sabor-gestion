using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class UnidadMedida
{
    public long UnidadMedidaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<Insumo> Insumo { get; set; } = new List<Insumo>();

    public virtual ICollection<ProductoPresentacion> ProductoPresentacion { get; set; } = new List<ProductoPresentacion>();

    public virtual ICollection<ProveedorInsumo> ProveedorInsumo { get; set; } = new List<ProveedorInsumo>();

    public virtual ICollection<RecetaIngrediente> RecetaIngrediente { get; set; } = new List<RecetaIngrediente>();
}
