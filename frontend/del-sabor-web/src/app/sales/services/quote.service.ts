import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { QuoteDetail, QuoteOptions, QuotePage, QuoteSaved } from '../models/quote';
import { CartRequest } from '../models/commercial-cart';

export interface QuoteSaveRequest { carrito: CartRequest; vigenciaHasta: string | null; fechaEvento: string | null; tipoEvento: string | null; observaciones: string | null; }

@Injectable({ providedIn: 'root' })
export class QuoteService {
  private readonly http = inject(HttpClient); private readonly url = '/api/ventas/cotizaciones';
  list(filters: Record<string, string>, page: number, pageSize: number) { let params = new HttpParams().set('page', page).set('pageSize', pageSize); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<QuotePage>(this.url, { params }); }
  options() { return this.http.get<QuoteOptions>(`${this.url}/opciones`); }
  get(id: string) { return this.http.get<QuoteDetail>(`${this.url}/${encodeURIComponent(id)}`); }
  save(request: QuoteSaveRequest, id?: string) { return id ? this.http.put<QuoteSaved>(`${this.url}/${encodeURIComponent(id)}`, request) : this.http.post<QuoteSaved>(this.url, request); }
  delete(id: number) { return this.http.delete<void>(`${this.url}/${id}`); }
  changeStatus(id: string, estado: string, motivo: string | null) { return this.http.patch<{ cotizacionId: number; estadoAnterior: string; estadoActual: string }>(`${this.url}/${encodeURIComponent(id)}/estado`, { estado, motivo }); }
  createSale(id: string) { return this.http.post<{ ventaId: number; folio: string | null }>(`${this.url}/${encodeURIComponent(id)}/crear-venta`, {}); }
}
