import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { QuoteDetail, QuoteOptions, QuotePage } from '../models/quote';

@Injectable({ providedIn: 'root' })
export class QuoteService {
  private readonly http = inject(HttpClient); private readonly url = '/api/ventas/cotizaciones';
  list(filters: Record<string, string>, page: number, pageSize: number) { let params = new HttpParams().set('page', page).set('pageSize', pageSize); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<QuotePage>(this.url, { params }); }
  options() { return this.http.get<QuoteOptions>(`${this.url}/opciones`); }
  get(id: string) { return this.http.get<QuoteDetail>(`${this.url}/${encodeURIComponent(id)}`); }
}
