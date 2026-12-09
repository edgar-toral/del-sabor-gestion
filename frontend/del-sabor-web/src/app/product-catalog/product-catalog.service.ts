import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface ProductCategory { categoriaProductoId: number; nombre: string; descripcion: string | null; activa: boolean; fechaCreacion: string; fechaModificacion: string | null; }
export interface Product { productoId: number; categoriaProductoId: number; categoria: string; nombre: string; descripcion: string | null; tipoProducto: string | null; esPersonalizable: boolean; activo: boolean; fechaCreacion: string; fechaModificacion: string | null; }
export interface CategoryRequest { nombre: string; descripcion: string | null; }
export interface ProductRequest extends CategoryRequest { categoriaProductoId: number | null; tipoProducto: string; esPersonalizable: boolean; }

@Injectable({ providedIn: 'root' })
export class ProductCatalogService {
  private readonly http = inject(HttpClient);
  private readonly categoriesUrl = '/api/catalogos/categorias-producto'; private readonly productsUrl = '/api/erp/productos';
  categories(search = '') { return this.http.get<ProductCategory[]>(this.categoriesUrl, { params: new HttpParams().set('search', search) }); }
  products(search = '', categoryId = '', active = '') { let params = new HttpParams().set('search', search); if (categoryId) params = params.set('categoryId', categoryId); if (active) params = params.set('active', active); return this.http.get<Product[]>(this.productsUrl, { params }); }
  saveCategory(data: CategoryRequest, id?: number) { return id ? this.http.put<ProductCategory>(`${this.categoriesUrl}/${id}`, data) : this.http.post<ProductCategory>(this.categoriesUrl, data); }
  saveProduct(data: ProductRequest, id?: number) { return id ? this.http.put<Product>(`${this.productsUrl}/${id}`, data) : this.http.post<Product>(this.productsUrl, data); }
  status(kind: 'categories' | 'products', id: number, activo: boolean) { const url = kind === 'categories' ? this.categoriesUrl : this.productsUrl; return this.http.patch<void>(`${url}/${id}/estado`, { activo }); }
}
