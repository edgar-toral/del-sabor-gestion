using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class TareaCampania
{
    public long TareaCampaniaId { get; set; }

    public long CampaniaId { get; set; }

    public long? UsuarioId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaLimite { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Campania Campania { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
