using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class OrdenProduccion
{
    public long OrdenProduccionId { get; set; }

    public long? PedidoDetalleId { get; set; }

    public long ProductoId { get; set; }

    public long? RecetaId { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public decimal CantidadProducir { get; set; }

    public decimal? CantidadProducida { get; set; }

    public DateTime? FechaProgramada { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string Estado { get; set; } = null!;

    public long? UsuarioResponsableId { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<ConsumoProduccion> ConsumoProduccion { get; set; } = new List<ConsumoProduccion>();

    public virtual ICollection<LoteProductoTerminado> LoteProductoTerminado { get; set; } = new List<LoteProductoTerminado>();

    public virtual PedidoDetalle? PedidoDetalle { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Receta? Receta { get; set; }

    public virtual Usuario? UsuarioResponsable { get; set; }
}
