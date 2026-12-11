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

    public virtual DbSet<CanalVenta> CanalVenta { get; set; }

    public virtual DbSet<CategoriaProducto> CategoriaProducto { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Cotizacion> Cotizacion { get; set; }

    public virtual DbSet<CotizacionDetalle> CotizacionDetalle { get; set; }

    public virtual DbSet<FolioContador> FolioContador { get; set; }

    public virtual DbSet<MedioPago> MedioPago { get; set; }

    public virtual DbSet<PagoCliente> PagoCliente { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<PedidoDetalle> PedidoDetalle { get; set; }

    public virtual DbSet<PrecioProducto> PrecioProducto { get; set; }

    public virtual DbSet<Producto> Producto { get; set; }

    public virtual DbSet<Promocion> Promocion { get; set; }

    public virtual DbSet<PromocionCanal> PromocionCanal { get; set; }

    public virtual DbSet<PromocionCategoriaProducto> PromocionCategoriaProducto { get; set; }

    public virtual DbSet<PromocionDiaSemana> PromocionDiaSemana { get; set; }

    public virtual DbSet<PromocionProducto> PromocionProducto { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }

    public virtual DbSet<VentaDetalle> VentaDetalle { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CanalVenta>(entity =>
        {
            entity.ToTable("CanalVenta", "venta");

            entity.HasIndex(e => e.Nombre, "UQ_CanalVenta_Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CanalVenta_Activo");
            entity.Property(e => e.ComisionPorcentaje).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_CanalVenta_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<CategoriaProducto>(entity =>
        {
            entity.ToTable("CategoriaProducto", "producto");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriaProducto_Nombre").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_CategoriaProducto_Activa");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_CategoriaProducto_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente", "cliente");

            entity.HasIndex(e => e.Nombre, "IX_Cliente_Nombre");

            entity.HasIndex(e => e.Telefono, "IX_Cliente_Telefono").HasFilter("([Telefono] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Cliente_Activo");
            entity.Property(e => e.Direccion).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Cliente_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Notas).HasMaxLength(1500);
            entity.Property(e => e.RFC).HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(50);
            entity.Property(e => e.TipoCliente)
                .HasMaxLength(50)
                .HasDefaultValue("Particular", "DF_Cliente_Tipo");
        });

        modelBuilder.Entity<Cotizacion>(entity =>
        {
            entity.ToTable("Cotizacion", "venta");

            entity.HasIndex(e => e.ClienteId, "IX_Cotizacion_Cliente");

            entity.HasIndex(e => e.Estado, "IX_Cotizacion_Estado");

            entity.HasIndex(e => e.FechaCotizacion, "IX_Cotizacion_Fecha");

            entity.HasIndex(e => e.Folio, "UX_Cotizacion_Folio")
                .IsUnique()
                .HasFilter("([Folio] IS NOT NULL)");

            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Borrador", "DF_Cotizacion_Estado");
            entity.Property(e => e.FechaCotizacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Cotizacion_Fecha");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Cotizacion_FechaCreacion");
            entity.Property(e => e.Folio).HasMaxLength(50);
            entity.Property(e => e.Observaciones).HasMaxLength(2000);
            entity.Property(e => e.OtrosCargos).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoEvento).HasMaxLength(100);
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.Cotizacion)
                .HasForeignKey(d => d.CanalVentaId)
                .HasConstraintName("FK_Cotizacion_Canal");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Cotizacion)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Cotizacion_Cliente");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Cotizacion)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Cotizacion_Usuario");
        });

        modelBuilder.Entity<CotizacionDetalle>(entity =>
        {
            entity.ToTable("CotizacionDetalle", "venta");

            entity.HasIndex(e => e.CotizacionId, "IX_CotizacionDetalle_Cotizacion");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ImporteBruto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MotivoAjustePrecio).HasMaxLength(500);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Orden).HasDefaultValue(1, "DF_CotizacionDetalle_Orden");
            entity.Property(e => e.Personalizacion).HasMaxLength(2000);
            entity.Property(e => e.PrecioReferencia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalLinea).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.CotizacionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CotizacionDetalle_Cotizacion");

            entity.HasOne(d => d.PrecioProducto).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.PrecioProductoId)
                .HasConstraintName("FK_CotizacionDetalle_Precio");

            entity.HasOne(d => d.Producto).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CotizacionDetalle_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.CotizacionDetalle)
                .HasForeignKey(d => d.PromocionId)
                .HasConstraintName("FK_CotizacionDetalle_Promocion");
        });

        modelBuilder.Entity<FolioContador>(entity =>
        {
            entity.HasKey(e => new { e.TipoDocumento, e.Anio });

            entity.ToTable("FolioContador", "venta");

            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<MedioPago>(entity =>
        {
            entity.ToTable("MedioPago", "pago");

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
                .HasConstraintName("FK_MedioPago_UsuarioPropietario");
        });

        modelBuilder.Entity<PagoCliente>(entity =>
        {
            entity.ToTable("PagoCliente", "venta");

            entity.HasIndex(e => e.FechaPago, "IX_PagoCliente_Fecha");

            entity.HasIndex(e => e.PedidoId, "IX_PagoCliente_Pedido").HasFilter("([PedidoId] IS NOT NULL)");

            entity.HasIndex(e => e.VentaId, "IX_PagoCliente_Venta").HasFilter("([VentaId] IS NOT NULL)");

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_PagoCliente_FechaCreacion");
            entity.Property(e => e.FechaPago).HasDefaultValueSql("(sysutcdatetime())", "DF_PagoCliente_FechaPago");
            entity.Property(e => e.Monto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Referencia).HasMaxLength(200);
            entity.Property(e => e.TipoPago).HasMaxLength(30);

            entity.HasOne(d => d.Cliente).WithMany(p => p.PagoCliente)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_PagoCliente_Cliente");

            entity.HasOne(d => d.MedioPago).WithMany(p => p.PagoCliente)
                .HasForeignKey(d => d.MedioPagoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PagoCliente_MedioPago");

            entity.HasOne(d => d.Pedido).WithMany(p => p.PagoCliente)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_PagoCliente_Pedido");

            entity.HasOne(d => d.Usuario).WithMany(p => p.PagoCliente)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_PagoCliente_Usuario");

            entity.HasOne(d => d.Venta).WithMany(p => p.PagoCliente)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("FK_PagoCliente_Venta");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedido", "venta");

            entity.HasIndex(e => e.ClienteId, "IX_Pedido_Cliente");

            entity.HasIndex(e => e.CotizacionId, "IX_Pedido_Cotizacion");

            entity.HasIndex(e => e.Estado, "IX_Pedido_Estado");

            entity.HasIndex(e => e.FechaEntrega, "IX_Pedido_FechaEntrega");

            entity.HasIndex(e => e.Folio, "UX_Pedido_Folio")
                .IsUnique()
                .HasFilter("([Folio] IS NOT NULL)");

            entity.HasIndex(e => e.IdempotencyKey, "UX_Pedido_IdempotencyKey")
                .IsUnique()
                .HasFilter("([IdempotencyKey] IS NOT NULL)");

            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente", "DF_Pedido_Estado");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Pedido_FechaCreacion");
            entity.Property(e => e.FechaPedido).HasDefaultValueSql("(sysutcdatetime())", "DF_Pedido_FechaPedido");
            entity.Property(e => e.Folio).HasMaxLength(50);
            entity.Property(e => e.Observaciones).HasMaxLength(2000);
            entity.Property(e => e.OtrosCargos).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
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
            entity.ToTable("PedidoDetalle", "venta");

            entity.HasIndex(e => e.PedidoId, "IX_PedidoDetalle_Pedido");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ImporteBruto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MotivoAjustePrecio).HasMaxLength(500);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Orden).HasDefaultValue(1, "DF_PedidoDetalle_Orden");
            entity.Property(e => e.Personalizacion).HasMaxLength(2000);
            entity.Property(e => e.PrecioReferencia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalLinea).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CotizacionDetalle).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.CotizacionDetalleId)
                .HasConstraintName("FK_PedidoDetalle_CotizacionDetalle");

            entity.HasOne(d => d.Pedido).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDetalle_Pedido");

            entity.HasOne(d => d.PrecioProducto).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.PrecioProductoId)
                .HasConstraintName("FK_PedidoDetalle_Precio");

            entity.HasOne(d => d.Producto).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDetalle_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PedidoDetalle)
                .HasForeignKey(d => d.PromocionId)
                .HasConstraintName("FK_PedidoDetalle_Promocion");
        });

        modelBuilder.Entity<PrecioProducto>(entity =>
        {
            entity.ToTable("PrecioProducto", "venta");

            entity.HasIndex(e => new { e.CanalVentaId, e.ProductoId }, "IX_PrecioProducto_Canal").HasFilter("([CanalVentaId] IS NOT NULL)");

            entity.HasIndex(e => new { e.ClienteId, e.ProductoId }, "IX_PrecioProducto_Cliente").HasFilter("([ClienteId] IS NOT NULL)");

            entity.HasIndex(e => new { e.ProductoId, e.Activo, e.FechaInicio, e.FechaFin }, "IX_PrecioProducto_Producto");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_PrecioProducto_Activo");
            entity.Property(e => e.CantidadMaxima).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.CantidadMinima).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_PrecioProducto_FechaCreacion");
            entity.Property(e => e.Motivo).HasMaxLength(500);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Prioridad).HasDefaultValue(100, "DF_PrecioProducto_Prioridad");
            entity.Property(e => e.TipoPrecio).HasMaxLength(30);

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.CanalVentaId)
                .HasConstraintName("FK_PrecioProducto_CanalVenta");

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
            entity.ToTable("Producto", "producto");

            entity.HasIndex(e => e.CategoriaProductoId, "IX_Producto_Categoria");

            entity.HasIndex(e => e.Nombre, "IX_Producto_Nombre");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Producto_Activo");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Producto_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.TipoProducto).HasMaxLength(50);

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.Producto)
                .HasForeignKey(d => d.CategoriaProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Categoria");
        });

        modelBuilder.Entity<Promocion>(entity =>
        {
            entity.ToTable("Promocion", "venta");

            entity.HasIndex(e => new { e.Activa, e.FechaInicio, e.FechaFin }, "IX_Promocion_Vigencia");

            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Promocion_Activa");
            entity.Property(e => e.AgrupacionNxM).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Promocion_FechaCreacion");
            entity.Property(e => e.MontoDescuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.PorcentajeDescuento).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.PrecioFijo).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Prioridad).HasDefaultValue(100, "DF_Promocion_Prioridad");
            entity.Property(e => e.ReglaBeneficio).HasMaxLength(30);
            entity.Property(e => e.TipoPromocion).HasMaxLength(30);
        });

        modelBuilder.Entity<PromocionCanal>(entity =>
        {
            entity.ToTable("PromocionCanal", "venta");

            entity.HasIndex(e => new { e.PromocionId, e.CanalVentaId }, "UQ_PromocionCanal").IsUnique();

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.PromocionCanal)
                .HasForeignKey(d => d.CanalVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCanal_Canal");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionCanal)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCanal_Promocion");
        });

        modelBuilder.Entity<PromocionCategoriaProducto>(entity =>
        {
            entity.ToTable("PromocionCategoriaProducto", "venta");

            entity.HasIndex(e => new { e.PromocionId, e.CategoriaProductoId }, "UQ_PromocionCategoria").IsUnique();

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.PromocionCategoriaProducto)
                .HasForeignKey(d => d.CategoriaProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCategoria_Categoria");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionCategoriaProducto)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCategoria_Promocion");
        });

        modelBuilder.Entity<PromocionDiaSemana>(entity =>
        {
            entity.ToTable("PromocionDiaSemana", "venta");

            entity.HasIndex(e => e.PromocionId, "IX_PromocionDiaSemana_Promocion");

            entity.HasIndex(e => new { e.PromocionId, e.DiaSemana }, "UQ_PromocionDiaSemana_Promocion_Dia").IsUnique();

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_PromocionDiaSemana_FechaCreacion");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionDiaSemana)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionDiaSemana_Promocion");
        });

        modelBuilder.Entity<PromocionProducto>(entity =>
        {
            entity.ToTable("PromocionProducto", "venta");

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

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario", "seguridad");

            entity.HasIndex(e => e.Email, "UX_Usuario_Email")
                .IsUnique()
                .HasFilter("([Email] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Usuario_Activo");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Usuario_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Rol).HasMaxLength(50);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.ToTable("Venta", "venta");

            entity.HasIndex(e => e.CanalVentaId, "IX_Venta_Canal");

            entity.HasIndex(e => e.ClienteId, "IX_Venta_Cliente");

            entity.HasIndex(e => e.FechaVenta, "IX_Venta_Fecha");

            entity.HasIndex(e => e.Folio, "UX_Venta_Folio")
                .IsUnique()
                .HasFilter("([Folio] IS NOT NULL)");

            entity.HasIndex(e => e.PedidoId, "UX_Venta_Pedido")
                .IsUnique()
                .HasFilter("([PedidoId] IS NOT NULL)");

            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Registrada", "DF_Venta_Estado");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())", "DF_Venta_FechaCreacion");
            entity.Property(e => e.FechaVenta).HasDefaultValueSql("(sysutcdatetime())", "DF_Venta_FechaVenta");
            entity.Property(e => e.Folio).HasMaxLength(50);
            entity.Property(e => e.Observaciones).HasMaxLength(1500);
            entity.Property(e => e.OtrosCargos).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TipoOrigen).HasMaxLength(30);
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CanalVenta).WithMany(p => p.Venta)
                .HasForeignKey(d => d.CanalVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_Canal");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Venta)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Venta_Cliente");

            entity.HasOne(d => d.Cotizacion).WithMany(p => p.Venta)
                .HasForeignKey(d => d.CotizacionId)
                .HasConstraintName("FK_Venta_Cotizacion");

            entity.HasOne(d => d.Pedido).WithOne(p => p.Venta)
                .HasForeignKey<Venta>(d => d.PedidoId)
                .HasConstraintName("FK_Venta_Pedido");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Venta)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Venta_Usuario");
        });

        modelBuilder.Entity<VentaDetalle>(entity =>
        {
            entity.ToTable("VentaDetalle", "venta");

            entity.HasIndex(e => e.ProductoId, "IX_VentaDetalle_Producto");

            entity.HasIndex(e => e.VentaId, "IX_VentaDetalle_Venta");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.DescuentoManual).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescuentoPromocion).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ImporteBruto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MotivoAjustePrecio).HasMaxLength(500);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Orden).HasDefaultValue(1, "DF_VentaDetalle_Orden");
            entity.Property(e => e.Personalizacion).HasMaxLength(2000);
            entity.Property(e => e.PrecioReferencia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalLinea).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.CotizacionDetalle).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.CotizacionDetalleId)
                .HasConstraintName("FK_VentaDetalle_CotizacionDetalle");

            entity.HasOne(d => d.PedidoDetalle).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.PedidoDetalleId)
                .HasConstraintName("FK_VentaDetalle_PedidoDetalle");

            entity.HasOne(d => d.PrecioProducto).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.PrecioProductoId)
                .HasConstraintName("FK_VentaDetalle_Precio");

            entity.HasOne(d => d.Producto).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaDetalle_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.PromocionId)
                .HasConstraintName("FK_VentaDetalle_Promocion");

            entity.HasOne(d => d.Venta).WithMany(p => p.VentaDetalle)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VentaDetalle_Venta");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
