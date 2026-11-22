using System;
using System.Collections.Generic;

namespace DelSabor.Infrastructure.Persistence.Entities;

public partial class Compra
{
    public long CompraId { get; set; }

    public long ProveedorId { get; set; }

    public long? UsuarioId { get; set; }

    public DateTime FechaCompra { get; set; }

    public string? Folio { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal Envio { get; set; }

    public decimal Total { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string TipoCompra { get; set; } = null!;

    public long? CanalCompraId { get; set; }

    public DateTime? FechaRecepcion { get; set; }

    public string? VendedorExterno { get; set; }

    public string? NumeroOrdenExterna { get; set; }

    public virtual ICollection<Activo> Activo { get; set; } = new List<Activo>();

    public virtual CanalCompra? CanalCompra { get; set; }

    public virtual ICollection<CompraDetalle> CompraDetalle { get; set; } = new List<CompraDetalle>();

    public virtual ICollection<CompraPago> CompraPago { get; set; } = new List<CompraPago>();

    public virtual ICollection<GastoNegocio> GastoNegocio { get; set; } = new List<GastoNegocio>();

    public virtual ICollection<MovimientoCuentaSocio> MovimientoCuentaSocio { get; set; } = new List<MovimientoCuentaSocio>();

    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
