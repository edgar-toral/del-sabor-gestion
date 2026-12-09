import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { SalesChannel, SalesChannelRequest } from '../models/sales-channel';

@Injectable({ providedIn: 'root' })
export class SalesChannelService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/ventas/canales';

  list() { return this.http.get<SalesChannel[]>(this.url); }
  create(request: SalesChannelRequest) { return this.http.post<SalesChannel>(this.url, request); }
  update(id: number, request: SalesChannelRequest) { return this.http.put<SalesChannel>(`${this.url}/${id}`, request); }
  setActive(id: number, activo: boolean) { return this.http.patch<void>(`${this.url}/${id}/estado`, { activo }); }
}
