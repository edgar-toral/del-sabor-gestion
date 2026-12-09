/** Datos básicos de un canal de venta; el contrato de la API se definirá al implementar el endpoint. */
export interface SalesChannel {
  canalVentaId: number;
  nombre: string;
  descripcion: string | null;
  activo: boolean;
}
