using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class MedioPago
{
    public long MedioPagoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public long? UsuarioPropietarioId { get; set; }

    public bool EsDelNegocio { get; set; }

    public string? Institucion { get; set; }

    public string? Ultimos4 { get; set; }

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ICollection<PagoCliente> PagoCliente { get; set; } = new List<PagoCliente>();

    public virtual Usuario? UsuarioPropietario { get; set; }
}
