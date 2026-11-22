using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Proveedor
{
    public long ProveedorId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? RFC { get; set; }

    public string? NombreContacto { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public string? Notas { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Compra> Compra { get; set; } = new List<Compra>();

    public virtual ICollection<ProveedorInsumo> ProveedorInsumo { get; set; } = new List<ProveedorInsumo>();
}
