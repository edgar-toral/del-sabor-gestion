import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { OrderDetail, OrderOptions, OrderPage } from '../models/order';
import { OrderSummary } from '../models/quote';
import { CartRequest } from '../models/commercial-cart';

export interface DirectOrderRequest { carrito: CartRequest; fechaEntrega: string; observaciones: string | null; }

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  createFromQuote(id: string, fechaEntrega: string | null) { return this.http.post<OrderSummary>(`/api/ventas/cotizaciones/${encodeURIComponent(id)}/crear-pedido`, { fechaEntrega }); }
  get(id: string) { return this.http.get<OrderDetail>(`/api/ventas/pedidos/${encodeURIComponent(id)}`); }
  list(filters: Record<string, string>, page: number, pageSize: number) { let params = new HttpParams().set('page', page).set('pageSize', pageSize); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<OrderPage>('/api/ventas/pedidos', { params }); }
  options() { return this.http.get<OrderOptions>('/api/ventas/pedidos/opciones'); }
  createDirect(request: DirectOrderRequest, key: string) { return this.http.post<OrderSummary>('/api/ventas/pedidos', request, { headers: { 'Idempotency-Key': key } }); }
  changeStatus(id: string, estado: string) { return this.http.patch<{ pedidoId: number; estadoAnterior: string; estadoActual: string }>(`/api/ventas/pedidos/${encodeURIComponent(id)}/estado`, { estado }); }
  createSale(id: string) { return this.http.post<{ ventaId: number; folio: string | null }>(`/api/ventas/pedidos/${encodeURIComponent(id)}/crear-venta`, {}); }
}
