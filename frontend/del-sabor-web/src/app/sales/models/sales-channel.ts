export interface SalesChannel {
  canalVentaId: number;
  nombre: string;
  descripcion: string | null;
  comisionPorcentaje: number | null;
  activo: boolean;
  fechaCreacion: string;
  fechaModificacion: string | null;
}

export interface SalesChannelRequest {
  nombre: string;
  descripcion: string | null;
  comisionPorcentaje: number | null;
}
