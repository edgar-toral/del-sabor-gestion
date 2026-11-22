using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class GastoNegocio
{
    public long GastoNegocioId { get; set; }

    public long CategoriaGastoId { get; set; }

    public long? CompraId { get; set; }

    public long? MedioPagoId { get; set; }

    public DateOnly Fecha { get; set; }

    public string Concepto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Monto { get; set; }

    public long? UsuarioId { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual CategoriaGasto CategoriaGasto { get; set; } = null!;

    public virtual Compra? Compra { get; set; }

    public virtual MedioPago? MedioPago { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
