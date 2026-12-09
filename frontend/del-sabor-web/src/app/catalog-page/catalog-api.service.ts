import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

export type CatalogKind = 'units' | 'categories' | 'productCategories' | 'suppliers' | 'supplies' | 'supplierSupplies' | 'purchaseChannels';

@Injectable({ providedIn: 'root' })
export class CatalogApiService {
  private readonly paths: Record<CatalogKind, string> = {
    units: '/api/catalogos/unidades-medida', categories: '/api/catalogos/categorias-insumo', productCategories: '/api/catalogos/categorias-producto', suppliers: '/api/erp/proveedores', supplies: '/api/erp/insumos', supplierSupplies: '/api/erp/proveedor-insumos', purchaseChannels: '/api/erp/canales-compra'
  };
  constructor(private http: HttpClient) {}
  list(kind: CatalogKind, query: Record<string, string | number | boolean | null | undefined> = {}) {
    let params = new HttpParams();
    Object.entries(query).forEach(([key, value]) => { if (value !== null && value !== undefined && value !== '') params = params.set(key, value); });
    return this.http.get<any[]>(this.paths[kind], { params });
  }
  save(kind: CatalogKind, value: any, id?: number) { return id ? this.http.put<any>(`${this.paths[kind]}/${id}`, value) : this.http.post<any>(this.paths[kind], value); }
  toggle(kind: CatalogKind, id: number) { return this.http.patch(`${this.paths[kind]}/${id}/toggle-active`, {}); }
}
