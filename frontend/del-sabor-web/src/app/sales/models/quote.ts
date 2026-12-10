export interface Quote { cotizacionId: number; folio: string | null; clienteId: number | null; cliente: string | null; canalVentaId: number | null; canal: string | null; fechaCotizacion: string; vigenciaHasta: string | null; fechaEvento: string | null; tipoEvento: string | null; estado: string; subtotal: number; descuentoPromocion: number; descuentoManual: number; otrosCargos: number; total: number; vencida: boolean; }
export interface QuotePage { items: Quote[]; page: number; pageSize: number; totalItems: number; }
export interface QuoteDetail { cotizacion: Quote; observaciones: string | null; }
export interface QuoteOption { id: number; nombre: string; activo: boolean; }
export interface QuoteOptions { clientes: QuoteOption[]; canales: QuoteOption[]; }
