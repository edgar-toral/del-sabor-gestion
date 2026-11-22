using System;
using System.Collections.Generic;
using DelSabor.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace DelSabor.Infrastructure.Persistence;

public partial class DelSaborDbContext : DbContext
{
    public DelSaborDbContext(DbContextOptions<DelSaborDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activo> Activo { get; set; }

    public virtual DbSet<Caja> Caja { get; set; }

    public virtual DbSet<Campania> Campania { get; set; }

    public virtual DbSet<CampaniaProducto> CampaniaProducto { get; set; }

    public virtual DbSet<CanalCompra> CanalCompra { get; set; }

    public virtual DbSet<CanalVenta> CanalVenta { get; set; }

    public virtual DbSet<CategoriaActivo> CategoriaActivo { get; set; }

    public virtual DbSet<CategoriaGasto> CategoriaGasto { get; set; }

    public virtual DbSet<CategoriaInsumo> CategoriaInsumo { get; set; }

    public virtual DbSet<CategoriaProducto> CategoriaProducto { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Compra> Compra { get; set; }

    public virtual DbSet<CompraDetalle> CompraDetalle { get; set; }

    public virtual DbSet<CompraPago> CompraPago { get; set; }

    public virtual DbSet<ConsumoProduccion> ConsumoProduccion { get; set; }

    public virtual DbSet<Cotizacion> Cotizacion { get; set; }

    public virtual DbSet<CotizacionDetalle> CotizacionDetalle { get; set; }

    public virtual DbSet<CuentaSocio> CuentaSocio { get; set; }

    public virtual DbSet<Degustacion> Degustacion { get; set; }

    public virtual DbSet<GastoNegocio> GastoNegocio { get; set; }

    public virtual DbSet<Insumo> Insumo { get; set; }

    public virtual DbSet<LoteInventario> LoteInventario { get; set; }

    public virtual DbSet<LoteProductoTerminado> LoteProductoTerminado { get; set; }

    public virtual DbSet<MedioPago> MedioPago { get; set; }

    public virtual DbSet<MovimientoCaja> MovimientoCaja { get; set; }

    public virtual DbSet<MovimientoCuentaSocio> MovimientoCuentaSocio { get; set; }

    public virtual DbSet<MovimientoInventario> MovimientoInventario { get; set; }

    public virtual DbSet<MovimientoProductoTerminado> MovimientoProductoTerminado { get; set; }

    public virtual DbSet<OrdenProduccion> OrdenProduccion { get; set; }

    public virtual DbSet<Pago> Pago { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<PedidoDetalle> PedidoDetalle { get; set; }

    public virtual DbSet<PrecioProducto> PrecioProducto { get; set; }

    public virtual DbSet<Producto> Producto { get; set; }

    public virtual DbSet<ProductoCanal> ProductoCanal { get; set; }

    public virtual DbSet<ProductoPresentacion> ProductoPresentacion { get; set; }

    public virtual DbSet<ProductoReceta> ProductoReceta { get; set; }

    public virtual DbSet<Promocion> Promocion { get; set; }

    public virtual DbSet<PromocionProducto> PromocionProducto { get; set; }

    public virtual DbSet<Proveedor> Proveedor { get; set; }

    public virtual DbSet<ProveedorInsumo> ProveedorInsumo { get; set; }

    public virtual DbSet<Receta> Receta { get; set; }

    public virtual DbSet<RecetaIngrediente> RecetaIngrediente { get; set; }

    public virtual DbSet<SeguimientoCliente> SeguimientoCliente { get; set; }

    public virtual DbSet<SesionCaja> SesionCaja { get; set; }

    public virtual DbSet<TareaCampania> TareaCampania { get; set; }

    public virtual DbSet<Ticket> Ticket { get; set; }

    public virtual DbSet<UnidadMedida> UnidadMedida { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<VentaPOS> VentaPOS { get; set; }

    public virtual DbSet<VentaPOSDetalle> VentaPOSDetalle { get; set; }

    public virtual DbSet<VentaPOSPago> VentaPOSPago { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activo>(entity =>
        {
            entity.HasKey(e => e.ActivoId).HasName("PK__Activo__69D2278DF4AB717F");

            entity.HasIndex(e => e.CompraId, "IX_Activo_Compra");

            entity.Property(e => e.CostoAdquisicion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Activo", "DF_Activo_Estado");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Activo_FechaCreacion");
            entity.Property(e => e.Marca).HasMaxLength(100);
            entity.Property(e => e.Modelo).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.NumeroSerie).HasMaxLength(200);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Ubicacion).HasMaxLength(250);

            entity.HasOne(d => d.CategoriaActivo).WithMany(p => p.Activo)
                .HasForeignKey(d => d.CategoriaActivoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Activo_Categoria");

            entity.HasOne(d => d.Compra).WithMany(p => p.Activo)
                .HasForeignKey(d => d.CompraId)
                .HasConstraintName("FK_Activo_Compra");

            entity.HasOne(d => d.ResponsableUsuario).WithMany(p => p.ActivoNavigation)
                .HasForeignKey(d => d.ResponsableUsuarioId)
                .HasConstraintName("FK_Activo_Responsable");
        });

        modelBuilder.Entity<Caja>(entity =>
        {
            entity.HasKey(e => e.CajaId).HasName("PK__Caja__A74F8707557F1CE9");

            entity.HasIndex(e => e.Nombre, "UQ_Caja_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Caja_Activa");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Campania>(entity =>
        {
            entity.HasKey(e => e.CampaniaId).HasName("PK__Campania__C3E6502C72B6FCF3");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(1500);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Planeacion");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Presupuesto).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<CampaniaProducto>(entity =>
        {
            entity.HasKey(e => e.CampaniaProductoId).HasName("PK__Campania__4A1434D2551F50C1");

            entity.HasIndex(e => new { e.CampaniaId, e.ProductoId }, "UQ_CampaniaProducto").IsUnique();

            entity.HasOne(d => d.Campania).WithMany(p => p.CampaniaProducto)
                .HasForeignKey(d => d.CampaniaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CampaniaProducto_Campania");

            entity.HasOne(d => d.Producto).WithMany(p => p.CampaniaProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CampaniaProducto_Producto");
        });

        modelBuilder.Entity<CanalCompra>(entity =>
        {
            entity.HasKey(e => e.CanalCompraId).HasName("PK__CanalCom__4627AF4454DECF4D");

            entity.HasIndex(e => e.Nombre, "UQ_CanalCompra_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CanalCompra_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_CanalCompra_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CanalVenta>(entity =>
        {
            entity.HasKey(e => e.CanalVentaId).HasName("PK__CanalVen__5DF055E7CE0CB7A2");

            entity.HasIndex(e => e.Nombre, "UQ_CanalVenta_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.ComisionPorcentaje).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CategoriaActivo>(entity =>
        {
            entity.HasKey(e => e.CategoriaActivoId).HasName("PK__Categori__B61D740077F87F5C");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriaActivo_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_CategoriaActivo_Activa");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CategoriaGasto>(entity =>
        {
            entity.HasKey(e => e.CategoriaGastoId).HasName("PK__Categori__4105E5C7A42720DA");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriaGasto_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_CategoriaGasto_Activa");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CategoriaInsumo>(entity =>
        {
            entity.HasKey(e => e.CategoriaInsumoId).HasName("PK__Categori__FEAB3F843547B5CC");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriaInsumo_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CategoriaProducto>(entity =>
        {
            entity.HasKey(e => e.CategoriaProductoId).HasName("PK__Categori__7C808EBC293DC318");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriaProducto_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.ClienteId).HasName("PK__Cliente__71ABD087024FD640");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Direccion).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Notas).HasMaxLength(1000);
            entity.Property(e => e.RFC).HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(50);
            entity.Property(e => e.TipoCliente)
                .HasMaxLength(50)
                .HasDefaultValue("Particular");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.CompraId).HasName("PK__Compra__067DA74501430A09");

            entity.HasIndex(e => e.CanalCompraId, "IX_Compra_CanalCompra");

            entity.HasIndex(e => e.FechaCompra, "IX_Compra_Fecha");

            entity.HasIndex(e => e.TipoCompra, "IX_Compra_TipoCompra");

            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Envio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaCompra).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Folio).HasMaxLength(100);
            entity.Property(e => e.NumeroOrdenExterna).HasMaxLength(150);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoCompra)
                .HasMaxLength(30)
                .HasDefaultValue("Inventario", "DF_Compra_TipoCompra");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VendedorExterno).HasMaxLength(200);

            entity.HasOne(d => d.CanalCompra).WithMany(p => p.Compra)
                .HasForeignKey(d => d.CanalCompraId)
                .HasConstraintName("FK_Compra_CanalCompra");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Compra)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Compra_Proveedor");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Compra)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Compra_Usuario");
        });

        modelBuilder.Entity<CompraDetalle>(entity =>
        {
            entity.HasKey(e => e.CompraDetalleId).HasName("PK__CompraDe__C400EFA5D27A9EA4");

            entity.HasIndex(e => e.InsumoId, "IX_CompraDetalle_Insumo");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoDetalle)
                .HasMaxLength(30)
                .HasDefaultValue("Insumo", "DF_CompraDetalle_Tipo");

            entity.HasOne(d => d.Compra).WithMany(p => p.CompraDetalle)
                .HasForeignKey(d => d.CompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompraDetalle_Compra");

            entity.HasOne(d => d.Insumo).WithMany(p => p.CompraDetalle)
                .HasForeignKey(d => d.InsumoId)
                .HasConstraintName("FK_CompraDetalle_Insumo");
        });

        modelBuilder.Entity<CompraPago>(entity =>
        {
            entity.HasKey(e => e.CompraPagoId).HasName("PK__CompraPa__8428AC337B8F37C9");

            entity.HasIndex(e => e.CompraId, "IX_CompraPago_Compra");

            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysutcdatetime())", "DF_CompraPago_FechaPago");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Referencia).HasMaxLength(200);

            entity.HasOne(d => d.Compra).WithMany(p => p.CompraPago)
                .HasForeignKey(d => d.CompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompraPago_Compra");

            entity.HasOne(d => d.MedioPago).WithMany(p => p.CompraPago)
                .HasForeignKey(d => d.MedioPagoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompraPago_MedioPago");
        });

        modelBuilder.Entity<ConsumoProduccion>(entity =>
        {
            entity.HasKey(e => e.ConsumoProduccionId).HasName("PK__ConsumoP__E056D38E0A0BFA52");

            entity.Property(e => e.CantidadEsperada).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadReal).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaConsumo).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Insumo).WithMany(p => p.ConsumoProduccion)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsumoProduccion_Insumo");

            entity.HasOne(d => d.LoteInventario).WithMany(p => p.ConsumoProduccion)
                .HasForeignKey(d => d.LoteInventarioId)
                .HasConstraintName("FK_ConsumoProduccion_Lote");

            entity.HasOne(d => d.OrdenProduccion).WithMany(p => p.ConsumoProduccion)
                .HasForeignKey(d => d.OrdenProduccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsumoProduccion_Orden");
        });

        modelBuilder.Entity<Cotizacion>(entity =>
        {
            entity.HasKey(e => e.CotizacionId).HasName("PK__Cotizaci__30443A7938FC8750");

            entity.HasIndex(e => e.ClienteId, "IX_Cotizacion_Cliente");

            entity.HasIndex(e => e.Estado, "IX_Cotizacion_Estado");

            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Borrador");
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(2000);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoEvento).HasMaxLength(100);
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Cotizacion)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cotizacion_Cliente");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Cotizacion)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Cotizacion_Usuario");
        });

        modelBuilder.Entity<CotizacionDetalle>(entity =>
        {
            entity.HasKey(e => e.CotizacionDetalleId).HasName("PK__Cotizaci__A4319C5B46F4C975");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Personalizacion).HasMaxLength(2000);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.CotizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CotizacionDetalle_Cotizacion");

            entity.HasOne(d => d.Producto).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_CotizacionDetalle_Producto");
        });

        modelBuilder.Entity<CuentaSocio>(entity =>
        {
            entity.HasKey(e => e.CuentaSocioId).HasName("PK__CuentaSo__4270D7D043854FD2");

            entity.HasIndex(e => e.UsuarioId, "UQ_CuentaSocio_Usuario").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_CuentaSocio_Activa");
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.Usuario).WithOne(p => p.CuentaSocio)
                .HasForeignKey<CuentaSocio>(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CuentaSocio_Usuario");
        });

        modelBuilder.Entity<Degustacion>(entity =>
        {
            entity.HasKey(e => e.DegustacionId).HasName("PK__Degustac__D3ABFC4C61943B9E");

            entity.Property(e => e.CostoReal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1500);
            entity.Property(e => e.Resultado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Degustacion)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Degustacion_Cliente");

            entity.HasOne(d => d.Pedido).WithMany(p => p.Degustacion)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Degustacion_Pedido");
        });

        modelBuilder.Entity<GastoNegocio>(entity =>
        {
            entity.HasKey(e => e.GastoNegocioId).HasName("PK__GastoNeg__79CFB3EAE4118511");

            entity.Property(e => e.Concepto).HasMaxLength(250);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_GastoNegocio_FechaCreacion");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);

            entity.HasOne(d => d.CategoriaGasto).WithMany(p => p.GastoNegocio)
                .HasForeignKey(d => d.CategoriaGastoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GastoNegocio_Categoria");

            entity.HasOne(d => d.Compra).WithMany(p => p.GastoNegocio)
                .HasForeignKey(d => d.CompraId)
                .HasConstraintName("FK_GastoNegocio_Compra");

            entity.HasOne(d => d.MedioPago).WithMany(p => p.GastoNegocio)
                .HasForeignKey(d => d.MedioPagoId)
                .HasConstraintName("FK_GastoNegocio_MedioPago");

            entity.HasOne(d => d.Usuario).WithMany(p => p.GastoNegocio)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_GastoNegocio_Usuario");
        });

        modelBuilder.Entity<Insumo>(entity =>
        {
            entity.HasKey(e => e.InsumoId).HasName("PK__Insumo__C10BE956A5C52BA4");

            entity.HasIndex(e => e.CategoriaInsumoId, "IX_Insumo_Categoria");

            entity.HasIndex(e => e.Nombre, "UQ_Insumo_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CostoPromedio).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.StockMinimo).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.CategoriaInsumo).WithMany(p => p.Insumo)
                .HasForeignKey(d => d.CategoriaInsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Insumo_Categoria");

            entity.HasOne(d => d.UnidadBase).WithMany(p => p.Insumo)
                .HasForeignKey(d => d.UnidadBaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Insumo_Unidad");
        });

        modelBuilder.Entity<LoteInventario>(entity =>
        {
            entity.HasKey(e => e.LoteInventarioId).HasName("PK__LoteInve__FB4FFB74F96289C8");

            entity.HasIndex(e => e.FechaCaducidad, "IX_LoteInventario_Caducidad");

            entity.HasIndex(e => e.InsumoId, "IX_LoteInventario_Insumo");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CantidadDisponible).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadInicial).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadReservada).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CodigoLote).HasMaxLength(100);
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaEntrada).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);

            entity.HasOne(d => d.CompraDetalle).WithMany(p => p.LoteInventario)
                .HasForeignKey(d => d.CompraDetalleId)
                .HasConstraintName("FK_LoteInventario_CompraDetalle");

            entity.HasOne(d => d.Insumo).WithMany(p => p.LoteInventario)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoteInventario_Insumo");
        });

        modelBuilder.Entity<LoteProductoTerminado>(entity =>
        {
            entity.HasKey(e => e.LoteProductoTerminadoId).HasName("PK__LoteProd__3F494A84CD799F4D");

            entity.HasIndex(e => e.FechaCaducidad, "IX_LoteProductoTerminado_Caducidad");

            entity.HasIndex(e => e.ProductoId, "IX_LoteProductoTerminado_Producto");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CantidadDisponible).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadInicial).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaProduccion).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.OrdenProduccion).WithMany(p => p.LoteProductoTerminado)
                .HasForeignKey(d => d.OrdenProduccionId)
                .HasConstraintName("FK_LoteProductoTerminado_Orden");

            entity.HasOne(d => d.Producto).WithMany(p => p.LoteProductoTerminado)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoteProductoTerminado_Producto");
        });

        modelBuilder.Entity<MedioPago>(entity =>
        {
            entity.HasKey(e => e.MedioPagoId).HasName("PK__MedioPag__6D5407EE77058FF0");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_MedioPago_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.EsDelNegocio).HasDefaultValue(true, "DF_MedioPago_EsDelNegocio");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_MedioPago_FechaCreacion");
            entity.Property(e => e.Institucion).HasMaxLength(150);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Tipo).HasMaxLength(40);
            entity.Property(e => e.Ultimos4).HasMaxLength(4);

            entity.HasOne(d => d.UsuarioPropietario).WithMany(p => p.MedioPago)
                .HasForeignKey(d => d.UsuarioPropietarioId)
                .HasConstraintName("FK_MedioPago_Usuario");
        });

        modelBuilder.Entity<MovimientoCaja>(entity =>
        {
            entity.HasKey(e => e.MovimientoCajaId).HasName("PK__Movimien__266F555F3FE23459");

            entity.Property(e => e.Concepto).HasMaxLength(250);
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysutcdatetime())", "DF_MovimientoCaja_Fecha");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.ReferenciaTipo).HasMaxLength(50);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(30);

            entity.HasOne(d => d.SesionCaja).WithMany(p => p.MovimientoCaja)
                .HasForeignKey(d => d.SesionCajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoCaja_Sesion");

            entity.HasOne(d => d.Usuario).WithMany(p => p.MovimientoCaja)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_MovimientoCaja_Usuario");
        });

        modelBuilder.Entity<MovimientoCuentaSocio>(entity =>
        {
            entity.HasKey(e => e.MovimientoCuentaSocioId).HasName("PK__Movimien__6AF113B529008447");

            entity.HasIndex(e => new { e.CuentaSocioId, e.FechaMovimiento }, "IX_MovimientoCuentaSocio_CuentaFecha");

            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysutcdatetime())", "DF_MovCuentaSocio_Fecha");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Referencia).HasMaxLength(200);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(20);

            entity.HasOne(d => d.Compra).WithMany(p => p.MovimientoCuentaSocio)
                .HasForeignKey(d => d.CompraId)
                .HasConstraintName("FK_MovCuentaSocio_Compra");

            entity.HasOne(d => d.CuentaSocio).WithMany(p => p.MovimientoCuentaSocio)
                .HasForeignKey(d => d.CuentaSocioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovCuentaSocio_Cuenta");
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.HasKey(e => e.MovimientoInventarioId).HasName("PK__Movimien__C3808B50F63FB748");

            entity.HasIndex(e => new { e.InsumoId, e.FechaMovimiento }, "IX_MovimientoInventario_InsumoFecha");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.ReferenciaTipo).HasMaxLength(50);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(50);

            entity.HasOne(d => d.Insumo).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoInventario_Insumo");

            entity.HasOne(d => d.LoteInventario).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.LoteInventarioId)
                .HasConstraintName("FK_MovimientoInventario_Lote");

            entity.HasOne(d => d.Usuario).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_MovimientoInventario_Usuario");
        });

        modelBuilder.Entity<MovimientoProductoTerminado>(entity =>
        {
            entity.HasKey(e => e.MovimientoProductoTerminadoId).HasName("PK__Movimien__23FF9D7D14BDF6F0");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaMovimiento).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.ReferenciaTipo).HasMaxLength(50);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(30);

            entity.HasOne(d => d.LoteProductoTerminado).WithMany(p => p.MovimientoProductoTerminado)
                .HasForeignKey(d => d.LoteProductoTerminadoId)
                .HasConstraintName("FK_MovProducto_Lote");

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientoProductoTerminado)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovProducto_Producto");
        });

        modelBuilder.Entity<OrdenProduccion>(entity =>
        {
            entity.HasKey(e => e.OrdenProduccionId).HasName("PK__OrdenPro__7E5CE9ABE9C1967E");

            entity.HasIndex(e => e.Estado, "IX_OrdenProduccion_Estado");

            entity.HasIndex(e => e.FechaProgramada, "IX_OrdenProduccion_Fecha");

            entity.Property(e => e.CantidadProducida).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadProducir).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadSolicitada).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Programada");
            entity.Property(e => e.Observaciones).HasMaxLength(2000);

            entity.HasOne(d => d.PedidoDetalle).WithMany(p => p.OrdenProduccion)
                .HasForeignKey(d => d.PedidoDetalleId)
                .HasConstraintName("FK_OrdenProduccion_PedidoDetalle");

            entity.HasOne(d => d.Producto).WithMany(p => p.OrdenProduccion)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdenProduccion_Producto");

            entity.HasOne(d => d.Receta).WithMany(p => p.OrdenProduccion)
                .HasForeignKey(d => d.RecetaId)
                .HasConstraintName("FK_OrdenProduccion_Receta");

            entity.HasOne(d => d.UsuarioResponsable).WithMany(p => p.OrdenProduccion)
                .HasForeignKey(d => d.UsuarioResponsableId)
                .HasConstraintName("FK_OrdenProduccion_Usuario");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.PagoId).HasName("PK__Pago__F00B613811180483");

            entity.HasIndex(e => e.PedidoId, "IX_Pago_Pedido");

            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.MetodoPago).HasMaxLength(30);
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Referencia).HasMaxLength(200);
            entity.Property(e => e.TipoPago).HasMaxLength(30);

            entity.HasOne(d => d.Pedido).WithMany(p => p.Pago)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Pedido");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Pago)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Pago_Usuario");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.PedidoId).HasName("PK__Pedido__09BA14308D90D8CC");

            entity.HasIndex(e => e.ClienteId, "IX_Pedido_Cliente");

            entity.HasIndex(e => e.Estado, "IX_Pedido_Estado");

            entity.HasIndex(e => e.FechaEntrega, "IX_Pedido_FechaEntrega");

            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaPedido).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Observaciones).HasMaxLength(2000);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoPedido)
                .HasMaxLength(30)
                .HasDefaultValue("Venta");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.CanalVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Canal");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Pedido_Cliente");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.CotizacionId)
                .HasConstraintName("FK_Pedido_Cotizacion");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Pedido_Usuario");
        });

        modelBuilder.Entity<PedidoDetalle>(entity =>
        {
            entity.HasKey(e => e.PedidoDetalleId).HasName("PK__PedidoDe__12156C43CCAA1D3B");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Personalizacion).HasMaxLength(2000);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Pedido).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDetalle_Pedido");

            entity.HasOne(d => d.Producto).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDetalle_Producto");
        });

        modelBuilder.Entity<PrecioProducto>(entity =>
        {
            entity.HasKey(e => e.PrecioProductoId).HasName("PK__PrecioPr__C803FDCA121CFB7A");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CantidadMinima).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.CanalVentaId)
                .HasConstraintName("FK_PrecioProducto_Canal");

            entity.HasOne(d => d.Cliente).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_PrecioProducto_Cliente");

            entity.HasOne(d => d.Producto).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrecioProducto_Producto");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductoId).HasName("PK__Producto__A430AEA38B49542D");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.TipoProducto)
                .HasMaxLength(50)
                .HasDefaultValue("Estandar", "DF_Producto_Tipo");

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.Producto)
                .HasForeignKey(d => d.CategoriaProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Categoria");
        });

        modelBuilder.Entity<ProductoCanal>(entity =>
        {
            entity.HasKey(e => e.ProductoCanalId).HasName("PK__Producto__06C2BDDE3AB5ADD2");

            entity.HasIndex(e => new { e.ProductoId, e.CanalVentaId }, "UQ_ProductoCanal").IsUnique();

            entity.Property(e => e.Disponible).HasDefaultValue(true);

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.ProductoCanal)
                .HasForeignKey(d => d.CanalVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoCanal_Canal");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoCanal)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoCanal_Producto");
        });

        modelBuilder.Entity<ProductoPresentacion>(entity =>
        {
            entity.HasKey(e => e.ProductoPresentacionId).HasName("PK__Producto__5C8237E40D11374F");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Obligatorio).HasDefaultValue(true);

            entity.HasOne(d => d.Insumo).WithMany(p => p.ProductoPresentacion)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoPresentacion_Insumo");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoPresentacion)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoPresentacion_Producto");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.ProductoPresentacion)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoPresentacion_Unidad");
        });

        modelBuilder.Entity<ProductoReceta>(entity =>
        {
            entity.HasKey(e => e.ProductoRecetaId).HasName("PK__Producto__B32A454D8EDFBB4C");

            entity.HasIndex(e => new { e.ProductoId, e.RecetaId }, "UQ_ProductoReceta").IsUnique();

            entity.Property(e => e.FactorRendimiento)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoReceta)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoReceta_Producto");

            entity.HasOne(d => d.Receta).WithMany(p => p.ProductoReceta)
                .HasForeignKey(d => d.RecetaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoReceta_Receta");
        });

        modelBuilder.Entity<Promocion>(entity =>
        {
            entity.HasKey(e => e.PromocionId).HasName("PK__Promocio__2DA61D9D0257FB2C");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.MontoDescuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.PorcentajeDescuento).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.PrecioFijo).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoPromocion).HasMaxLength(50);
        });

        modelBuilder.Entity<PromocionProducto>(entity =>
        {
            entity.HasKey(e => e.PromocionProductoId).HasName("PK__Promocio__64E3294757BB9887");

            entity.HasIndex(e => new { e.PromocionId, e.ProductoId }, "UQ_PromocionProducto").IsUnique();

            entity.HasOne(d => d.Producto).WithMany(p => p.PromocionProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionProducto_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionProducto)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionProducto_Promocion");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.ProveedorId).HasName("PK__Proveedo__61266A59F5991572");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Direccion).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.NombreContacto).HasMaxLength(150);
            entity.Property(e => e.Notas).HasMaxLength(1000);
            entity.Property(e => e.RFC).HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(50);
        });

        modelBuilder.Entity<ProveedorInsumo>(entity =>
        {
            entity.HasKey(e => e.ProveedorInsumoId).HasName("PK__Proveedo__20D06FF8E263CE12");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.ContenidoCantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.NombrePresentacion).HasMaxLength(150);
            entity.Property(e => e.PrecioReferencia).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Insumo).WithMany(p => p.ProveedorInsumo)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProveedorInsumo_Insumo");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.ProveedorInsumo)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProveedorInsumo_Proveedor");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.ProveedorInsumo)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProveedorInsumo_Unidad");
        });

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.HasKey(e => e.RecetaId).HasName("PK__Receta__03D077D8845A455A");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.RendimientoCantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.UnidadRendimiento).HasMaxLength(50);
            entity.Property(e => e.Version).HasDefaultValue(1);
        });

        modelBuilder.Entity<RecetaIngrediente>(entity =>
        {
            entity.HasKey(e => e.RecetaIngredienteId).HasName("PK__RecetaIn__790578799E7AE7DB");

            entity.HasIndex(e => e.InsumoId, "IX_RecetaIngrediente_Insumo");

            entity.HasIndex(e => e.RecetaId, "IX_RecetaIngrediente_Receta");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.Insumo).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.InsumoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecetaIngrediente_Insumo");

            entity.HasOne(d => d.Receta).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.RecetaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecetaIngrediente_Receta");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecetaIngrediente_Unidad");
        });

        modelBuilder.Entity<SeguimientoCliente>(entity =>
        {
            entity.HasKey(e => e.SeguimientoClienteId).HasName("PK__Seguimie__17F66F7CFB050BD3");

            entity.HasIndex(e => e.ClienteId, "IX_SeguimientoCliente_Cliente");

            entity.HasIndex(e => new { e.FechaProximoSeguimiento, e.Completado }, "IX_SeguimientoCliente_Proximo");

            entity.Property(e => e.Descripcion).HasMaxLength(1500);
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysutcdatetime())", "DF_SeguimientoCliente_Fecha");
            entity.Property(e => e.Tipo).HasMaxLength(40);

            entity.HasOne(d => d.Cliente).WithMany(p => p.SeguimientoCliente)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SeguimientoCliente_Cliente");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.SeguimientoCliente)
                .HasForeignKey(d => d.CotizacionId)
                .HasConstraintName("FK_SeguimientoCliente_Cotizacion");

            entity.HasOne(d => d.Usuario).WithMany(p => p.SeguimientoCliente)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_SeguimientoCliente_Usuario");
        });

        modelBuilder.Entity<SesionCaja>(entity =>
        {
            entity.HasKey(e => e.SesionCajaId).HasName("PK__SesionCa__D1DA360BB0AD5CBF");

            entity.Property(e => e.Diferencia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EfectivoContado).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EfectivoEsperado).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Abierta");
            entity.Property(e => e.FechaApertura).HasDefaultValueSql("(sysutcdatetime())", "DF_SesionCaja_Apertura");
            entity.Property(e => e.MontoInicial).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);

            entity.HasOne(d => d.Caja).WithMany(p => p.SesionCaja)
                .HasForeignKey(d => d.CajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionCaja_Caja");

            entity.HasOne(d => d.UsuarioApertura).WithMany(p => p.SesionCajaUsuarioApertura)
                .HasForeignKey(d => d.UsuarioAperturaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SesionCaja_UsuarioApertura");

            entity.HasOne(d => d.UsuarioCierre).WithMany(p => p.SesionCajaUsuarioCierre)
                .HasForeignKey(d => d.UsuarioCierreId)
                .HasConstraintName("FK_SesionCaja_UsuarioCierre");
        });

        modelBuilder.Entity<TareaCampania>(entity =>
        {
            entity.HasKey(e => e.TareaCampaniaId).HasName("PK__TareaCam__914523DCC1B00A1D");

            entity.Property(e => e.Descripcion).HasMaxLength(1500);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.Titulo).HasMaxLength(250);

            entity.HasOne(d => d.Campania).WithMany(p => p.TareaCampania)
                .HasForeignKey(d => d.CampaniaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TareaCampania_Campania");

            entity.HasOne(d => d.Usuario).WithMany(p => p.TareaCampania)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_TareaCampania_Usuario");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__Ticket__712CC60712384140");

            entity.HasIndex(e => e.Folio, "UQ_Ticket_Folio").IsUnique();

            entity.Property(e => e.FechaEmision).HasDefaultValueSql("(sysutcdatetime())", "DF_Ticket_Fecha");
            entity.Property(e => e.Folio).HasMaxLength(50);

            entity.HasOne(d => d.VentaPOS).WithMany(p => p.Ticket)
                .HasForeignKey(d => d.VentaPOSId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticket_VentaPOS");
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.UnidadMedidaId).HasName("PK__UnidadMe__33972861F6AF1EF3");

            entity.HasIndex(e => e.Nombre, "UQ_UnidadMedida_Nombre").IsUnique();

            entity.Property(e => e.Abreviatura).HasMaxLength(20);
            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuario__2B3DE7B8EB39E44E");

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Usuario_Activo");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Usuario_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Rol)
                .HasMaxLength(50)
                .HasDefaultValue("Socio", "DF_Usuario_Rol");
        });

        modelBuilder.Entity<VentaPOS>(entity =>
        {
            entity.HasKey(e => e.VentaPOSId).HasName("PK__VentaPOS__4F24C7C0C5B48FCE");

            entity.HasIndex(e => e.FechaVenta, "IX_VentaPOS_Fecha");

            entity.HasIndex(e => e.SesionCajaId, "IX_VentaPOS_Sesion");

            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Completada");
            entity.Property(e => e.FechaVenta).HasDefaultValueSql("(sysutcdatetime())", "DF_VentaPOS_Fecha");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.VentaPOS)
                .HasForeignKey(d => d.CanalVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOS_Canal");

            entity.HasOne(d => d.Cliente).WithMany(p => p.VentaPOS)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_VentaPOS_Cliente");

            entity.HasOne(d => d.Pedido).WithMany(p => p.VentaPOS)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_VentaPOS_Pedido");

            entity.HasOne(d => d.SesionCaja).WithMany(p => p.VentaPOS)
                .HasForeignKey(d => d.SesionCajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOS_Sesion");

            entity.HasOne(d => d.Usuario).WithMany(p => p.VentaPOS)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOS_Usuario");
        });

        modelBuilder.Entity<VentaPOSDetalle>(entity =>
        {
            entity.HasKey(e => e.VentaPOSDetalleId).HasName("PK__VentaPOS__E8B6A009F343FBB3");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Producto).WithMany(p => p.VentaPOSDetalle)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOSDetalle_Producto");

            entity.HasOne(d => d.VentaPOS).WithMany(p => p.VentaPOSDetalle)
                .HasForeignKey(d => d.VentaPOSId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOSDetalle_Venta");
        });

        modelBuilder.Entity<VentaPOSPago>(entity =>
        {
            entity.HasKey(e => e.VentaPOSPagoId).HasName("PK__VentaPOS__70F0EC881FBA23CE");

            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysutcdatetime())", "DF_VentaPOSPago_Fecha");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Referencia).HasMaxLength(200);

            entity.HasOne(d => d.MedioPago).WithMany(p => p.VentaPOSPago)
                .HasForeignKey(d => d.MedioPagoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOSPago_Medio");

            entity.HasOne(d => d.VentaPOS).WithMany(p => p.VentaPOSPago)
                .HasForeignKey(d => d.VentaPOSId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaPOSPago_Venta");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
