using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class ProveedorInsumo
{
    public long ProveedorInsumoId { get; set; }

    public long ProveedorId { get; set; }

    public long InsumoId { get; set; }

    public long UnidadMedidaId { get; set; }

    public string? NombrePresentacion { get; set; }

    public decimal ContenidoCantidad { get; set; }

    public decimal? PrecioReferencia { get; set; }

    public bool Activo { get; set; }

    public virtual Insumo Insumo { get; set; } = null!;

    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
