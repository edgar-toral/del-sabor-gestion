import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface PaymentSummary { totalPedido: number; totalPagado: number; saldoPendiente: number; estadoFinanciero: string; }
export interface OrderPayment { pagoClienteId: number; fechaPago: string; tipoPago: string; medioPago: string; monto: number; referencia: string | null; observaciones: string | null; usuario: string | null; }
export interface PaymentRequest { medioPagoId: number; tipoPago: string; monto: number; fechaPago: string; referencia: string | null; observaciones: string | null; }
@Injectable({ providedIn: 'root' })
export class OrderPaymentService {
  private http = inject(HttpClient);
  methods() { return this.http.get<{id: number; nombre: string}[]>('/api/ventas/pedidos/medios-pago'); }
  list(id: string) { return this.http.get<OrderPayment[]>(`/api/ventas/pedidos/${encodeURIComponent(id)}/pagos`); }
  create(id: string, request: PaymentRequest) { return this.http.post<{ pagoClienteId: number; pedidoId: number; resumen: PaymentSummary }>(`/api/ventas/pedidos/${encodeURIComponent(id)}/pagos`, request); }
}
