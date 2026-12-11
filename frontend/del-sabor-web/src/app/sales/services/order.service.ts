import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { OrderDetail } from '../models/order';
import { OrderSummary } from '../models/quote';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  createFromQuote(id: string, fechaEntrega: string | null) { return this.http.post<OrderSummary>(`/api/ventas/cotizaciones/${encodeURIComponent(id)}/crear-pedido`, { fechaEntrega }); }
  get(id: string) { return this.http.get<OrderDetail>(`/api/ventas/pedidos/${encodeURIComponent(id)}`); }
}
