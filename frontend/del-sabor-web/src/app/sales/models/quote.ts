export interface Quote { cotizacionId: number; folio: string | null; clienteId: number | null; cliente: string | null; canalVentaId: number | null; canal: string | null; fechaCotizacion: string; vigenciaHasta: string | null; fechaEvento: string | null; tipoEvento: string | null; estado: string; subtotal: number; descuentoPromocion: number; descuentoManual: number; otrosCargos: number; total: number; vencida: boolean; }
export interface QuotePage { items: Quote[]; page: number; pageSize: number; totalItems: number; }
export interface QuoteDetailLine { cotizacionDetalleId: number; productoId: number; precioProductoId: number | null; promocionId: number | null; promocion: string | null; descripcion: string | null; cantidad: number; precioReferencia: number | null; precioUnitario: number; importeBruto: number; descuentoManual: number; descuentoPromocion: number; totalLinea: number; motivoAjustePrecio: string | null; personalizacion: string | null; observaciones: string | null; orden: number; }
export interface OrderSummary { pedidoId: number; folio: string | null; estado: string; total: number; }
export interface QuoteDetail { cotizacion: Quote; observaciones: string | null; items: QuoteDetailLine[]; pedido: OrderSummary | null; venta: { ventaId: number; folio: string | null } | null; }
export interface QuoteSaved { cotizacionId: number; folio: string | null; estado: string; total: number; }
export interface QuoteOption { id: number; nombre: string; activo: boolean; }
export interface QuoteOptions { clientes: QuoteOption[]; canales: QuoteOption[]; }
