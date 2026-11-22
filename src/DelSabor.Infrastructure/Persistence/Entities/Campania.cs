using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Campania
{
    public long CampaniaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateOnly? FechaEvento { get; set; }

    public DateOnly? FechaInicioPlaneacion { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public decimal? Presupuesto { get; set; }

    public string Estado { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<CampaniaProducto> CampaniaProducto { get; set; } = new List<CampaniaProducto>();

    public virtual ICollection<TareaCampania> TareaCampania { get; set; } = new List<TareaCampania>();
}
