import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { CartOptions, CartRequest, CartResult } from '../models/commercial-cart';

@Injectable({ providedIn: 'root' })
export class CommercialCartService {
  private readonly http = inject(HttpClient);
  options() { return this.http.get<CartOptions>('/api/ventas/carrito/opciones'); }
  calculate(cart: CartRequest) { return this.http.post<CartResult>('/api/ventas/carrito/calcular', cart); }
}
