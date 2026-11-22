using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Activo
{
    public long ActivoId { get; set; }

    public long CategoriaActivoId { get; set; }

    public long? CompraId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public string? NumeroSerie { get; set; }

    public DateOnly? FechaCompra { get; set; }

    public decimal? CostoAdquisicion { get; set; }

    public int? VidaUtilMeses { get; set; }

    public string Estado { get; set; } = null!;

    public string? Ubicacion { get; set; }

    public long? ResponsableUsuarioId { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual CategoriaActivo CategoriaActivo { get; set; } = null!;

    public virtual Compra? Compra { get; set; }

    public virtual Usuario? ResponsableUsuario { get; set; }
}
