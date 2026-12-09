import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Price, PriceLookups, PriceRequest, PriceSaveResult, PriceResolveRequest, PriceResolveResult } from '../models/price';

@Injectable({ providedIn: 'root' })
export class PricingService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/ventas/precios';
  list(filters: Record<string, string>) { let params = new HttpParams(); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<Price[]>(this.url, { params }); }
  lookups() { return this.http.get<PriceLookups>(`${this.url}/opciones`); }
  save(request: PriceRequest, id?: number) { return id ? this.http.put<PriceSaveResult>(`${this.url}/${id}`, request) : this.http.post<PriceSaveResult>(this.url, request); }
  status(id: number, activo: boolean) { return this.http.patch<void>(`${this.url}/${id}/estado`, { activo }); }
  resolve(request: PriceResolveRequest) { return this.http.post<PriceResolveResult>(`${this.url}/resolver`, request); }
}
