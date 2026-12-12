import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { CartRequest } from '../models/commercial-cart';
import { PaymentRequest, PaymentSummary } from './order-payment.service';

export interface SaleListItem { ventaId: number; folio: string | null; fechaVenta: string; clienteId: number | null; cliente: string | null; canalVentaId: number; canal: string; tipoOrigen: string; pedidoId: number | null; pedidoFolio: string | null; cotizacionId: number | null; cotizacionFolio: string | null; estado: string; subtotal: number; descuentoPromocion: number; descuentoManual: number; otrosCargos: number; total: number; totalPagado: number; saldo: number; estadoFinanciero: string; }
export interface SalePage { items: SaleListItem[]; page: number; pageSize: number; totalItems: number; }
export interface PlatformEstimate { comisionPorcentaje: number | null; comisionEstimada: number | null; netoEstimado: number | null; }
@Injectable({ providedIn: 'root' })
export class SaleQueryService {
  private http = inject(HttpClient);
  list(filters: Record<string, string>, page: number, pageSize: number) { let params = new HttpParams().set('page', page).set('pageSize', pageSize); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<SalePage>('/api/ventas/ventas', { params }); }
  create(request: { carrito: CartRequest; observaciones: string | null; tipoOrigen?: string }) { return this.http.post<{ ventaId: number; folio: string | null; estado: string; total: number }>('/api/ventas/ventas', request); }
  platforms() { return this.http.get<{ id: number; nombre: string }[]>('/api/ventas/ventas/plataformas'); }
  estimate(id: number, total: number) { return this.http.get<PlatformEstimate>(`/api/ventas/ventas/plataformas/${id}/estimacion`, { params: { total } }); }
  createPayment(id: string, request: PaymentRequest) { return this.http.post<{ pagoClienteId: number; ventaId: number; resumen: PaymentSummary }>(`/api/ventas/ventas/${encodeURIComponent(id)}/pagos`, request); }
  changeStatus(id: string, estado: string) { return this.http.patch<{ ventaId: number; estadoAnterior: string; estadoActual: string }>(`/api/ventas/ventas/${encodeURIComponent(id)}/estado`, { estado }); }
}
