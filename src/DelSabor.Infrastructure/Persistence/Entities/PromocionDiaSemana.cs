using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PromocionDiaSemana
{
    public long PromocionDiaSemanaId { get; set; }

    public long PromocionId { get; set; }

    public byte DiaSemana { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Promocion Promocion { get; set; } = null!;
}
