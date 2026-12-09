export type PriceType = 'Base' | 'Cliente' | 'Canal' | 'Volumen' | 'Especial';
export interface PriceRequest { productoId: number | null; clienteId: number | null; canalVentaId: number | null; tipoPrecio: PriceType; cantidadMinima: number | null; cantidadMaxima: number | null; precio: number | null; fechaInicio: string; fechaFin: string | null; prioridad: number; motivo: string | null; }
export interface Price extends PriceRequest { precioProductoId: number; productoId: number; producto: string; cliente: string | null; canal: string | null; precio: number; activo: boolean; estado: string; fechaCreacion: string; fechaModificacion: string | null; }
export interface Lookup { id: number; nombre: string; activo: boolean; }
export interface PriceLookups { productos: Lookup[]; clientes: Lookup[]; canales: Lookup[]; }
export interface PriceSaveResult { precio: Price; posibleSolapamiento: boolean; }
export interface PriceResolveRequest { productoId: number | null; clienteId: number | null; canalVentaId: number | null; cantidad: number | null; fecha: string | null; }
export interface PriceResolveResult { productoId: number; clienteId: number | null; canalVentaId: number | null; cantidad: number; fecha: string; precioEncontrado: boolean; precio: number | null; precioReglaId: number | null; tipoPrecio: string | null; prioridad: number | null; motivo: string | null; }
