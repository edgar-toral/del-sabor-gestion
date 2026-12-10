import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Promotion, PromotionOptions, PromotionRequest } from '../models/promotion';

@Injectable({ providedIn: 'root' })
export class PromotionService {
  private readonly http = inject(HttpClient); private readonly url = '/api/ventas/promociones';
  list(filters: Record<string, string>) { let params = new HttpParams(); for (const [key, value] of Object.entries(filters)) if (value) params = params.set(key, value); return this.http.get<Promotion[]>(this.url, { params }); }
  get(id: number) { return this.http.get<Promotion>(`${this.url}/${id}`); }
  options() { return this.http.get<PromotionOptions>(`${this.url}/opciones`); }
  save(request: PromotionRequest, id?: number) { return id ? this.http.put<Promotion>(`${this.url}/${id}`, request) : this.http.post<Promotion>(this.url, request); }
  status(id: number, activa: boolean) { return this.http.patch<void>(`${this.url}/${id}/estado`, { activa }); }
}
