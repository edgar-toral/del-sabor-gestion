using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Insumo
{
    public long InsumoId { get; set; }

    public long CategoriaInsumoId { get; set; }

    public long UnidadBaseId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool ControlaCaducidad { get; set; }

    public decimal? StockMinimo { get; set; }

    public decimal? CostoPromedio { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual CategoriaInsumo CategoriaInsumo { get; set; } = null!;

    public virtual ICollection<CompraDetalle> CompraDetalle { get; set; } = new List<CompraDetalle>();

    public virtual ICollection<ConsumoProduccion> ConsumoProduccion { get; set; } = new List<ConsumoProduccion>();

    public virtual ICollection<LoteInventario> LoteInventario { get; set; } = new List<LoteInventario>();

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<ProductoPresentacion> ProductoPresentacion { get; set; } = new List<ProductoPresentacion>();

    public virtual ICollection<ProveedorInsumo> ProveedorInsumo { get; set; } = new List<ProveedorInsumo>();

    public virtual ICollection<RecetaIngrediente> RecetaIngrediente { get; set; } = new List<RecetaIngrediente>();

    public virtual UnidadMedida UnidadBase { get; set; } = null!;
}
