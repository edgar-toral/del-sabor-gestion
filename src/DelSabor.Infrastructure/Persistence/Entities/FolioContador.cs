using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class FolioContador
{
    public string TipoDocumento { get; set; } = null!;

    public int Anio { get; set; }

    public long UltimoConsecutivo { get; set; }
}
