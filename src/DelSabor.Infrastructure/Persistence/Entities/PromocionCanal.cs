using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class PromocionCanal
{
    public long PromocionCanalId { get; set; }

    public long PromocionId { get; set; }

    public long CanalVentaId { get; set; }

    public virtual CanalVenta CanalVenta { get; set; } = null!;

    public virtual Promocion Promocion { get; set; } = null!;
}
