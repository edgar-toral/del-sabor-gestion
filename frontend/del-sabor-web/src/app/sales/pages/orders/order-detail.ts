import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { OrderDetail } from '../../models/order';
import { OrderService } from '../../services/order.service';
import { FormsModule } from '@angular/forms';
import { OrderPayment, OrderPaymentService, PaymentRequest } from '../../services/order-payment.service';

@Component({ selector: 'app-order-detail', imports: [RouterLink, FormsModule], templateUrl: './order-detail.html', styleUrl: './orders.scss' })
export class OrderDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute); private readonly api = inject(OrderService); private readonly cd = inject(ChangeDetectorRef);
  private readonly paymentsApi = inject(OrderPaymentService);
  private readonly router = inject(Router);
  saleConfirm = false; saleSaving = false; saleError = ''; existingSaleId: number | null = null;
  payments: OrderPayment[] = []; methods: {id: number; nombre: string}[] = []; paymentsLoading = true; paymentsError = ''; paymentOpen = false; paymentSaving = false; paymentError = '';
  payment: PaymentRequest = { medioPagoId: 0, tipoPago: 'Anticipo', monto: 0, fechaPago: '', referencia: null, observaciones: null };
  order: OrderDetail | null = null; loading = true; error = ''; id = '';
  action: 'Confirmado' | 'Programado' | 'EnProduccion' | 'Listo' | 'Entregado' | 'Cancelado' | null = null; changing = false; actionError = ''; feedback = '';
  created = !!inject(Router).getCurrentNavigation()?.extras.state?.['created'];
  ngOnInit() { this.id = this.route.snapshot.paramMap.get('id') ?? ''; this.load(); this.loadPayments(); }
  loadPayments() { this.paymentsLoading = true; this.paymentsError = ''; this.paymentsApi.list(this.id).subscribe({ next: p => { this.payments = p; this.paymentsLoading = false; this.cd.markForCheck(); }, error: () => { this.paymentsError = 'No fue posible cargar los pagos.'; this.paymentsLoading = false; this.cd.markForCheck(); } }); }
  openPayment() {
    if (!this.order) return;
    const date = new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit' }).format(new Date());
    this.payment = { medioPagoId: 0, tipoPago: this.order.resumenPago.totalPagado > 0 ? 'Abono' : 'Anticipo', monto: 0, fechaPago: date + 'T12:00', referencia: null, observaciones: null };
    this.paymentError = ''; this.paymentOpen = true; this.methods = [];
    this.paymentsApi.methods().subscribe({ next: m => { this.methods = m; this.cd.markForCheck(); }, error: () => { this.paymentError = 'No fue posible cargar los medios de pago.'; this.cd.markForCheck(); } });
  }
  typeChanged() { if (this.payment.tipoPago === 'Liquidacion' && this.order) this.payment.monto = this.order.resumenPago.saldoPendiente; }
  savePayment() {
    if (this.paymentSaving || !this.order) return;
    if (!this.payment.medioPagoId || !this.payment.fechaPago || !this.payment.monto || this.payment.monto <= 0 || Math.abs(Math.round(this.payment.monto * 100) - this.payment.monto * 100) > 0.000001) { this.paymentError = 'Selecciona medio y fecha, e indica un monto mayor que cero con hasta dos decimales.'; return; }
    if (this.payment.monto > this.order.resumenPago.saldoPendiente) { this.paymentError = `El monto excede el saldo pendiente de ${this.money(this.order.resumenPago.saldoPendiente)}.`; return; }
    this.paymentSaving = true; this.paymentError = '';
    this.paymentsApi.create(this.id, this.payment).subscribe({ next: () => { this.paymentSaving = false; this.paymentOpen = false; this.feedback = 'Pago registrado correctamente.'; this.load(); this.loadPayments(); }, error: (e: HttpErrorResponse) => { this.paymentSaving = false; this.paymentError = Object.values(e.error?.errors ?? {}).flat().join(' ') || e.error?.detail || e.error?.title || 'No fue posible registrar el pago.'; this.load(); this.loadPayments(); this.cd.markForCheck(); } });
  }
  financialLabel(value: string) { return value === 'SinPago' ? 'Sin pago' : value === 'PagoParcial' ? 'Pago parcial' : 'Pagado'; }
  generateSale() { if (this.saleSaving) return; this.saleSaving = true; this.saleError = ''; this.api.createSale(this.id).subscribe({ next: sale => { this.saleSaving = false; this.router.navigate(['/ventas/ventas', sale.ventaId]); }, error: (e: HttpErrorResponse) => { this.saleSaving = false; this.saleError = e.error?.detail || e.error?.title || 'No fue posible generar la venta.'; this.existingSaleId = e.error?.ventaId ?? null; this.cd.markForCheck(); } }); }
  load() { this.loading = true; this.error = ''; this.api.get(this.id).subscribe({ next: result => { this.order = result; this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró el pedido.' : 'No fue posible cargar el pedido.'; this.loading = false; this.cd.markForCheck(); } }); }
  date(value: string | null, showTime = false) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); const time = value.slice(11, 16); return `${d}/${m}/${y}${showTime && time ? ' ' + time : ''}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
  label(value: string) { return value === 'EnProduccion' ? 'En producción' : value; }
  requestAction(action: 'Confirmado' | 'Programado' | 'EnProduccion' | 'Listo' | 'Entregado' | 'Cancelado') { this.action = action; this.actionError = ''; this.feedback = ''; }
  confirmAction() {
    if (!this.action || this.changing) return;
    this.changing = true; this.actionError = '';
    this.api.changeStatus(this.id, this.action).subscribe({ next: result => { this.changing = false; this.action = null; this.feedback = `Pedido marcado como ${this.label(result.estadoActual).toLocaleLowerCase('es')}.`; this.load(); }, error: (e: HttpErrorResponse) => { this.changing = false; this.actionError = e.status === 404 ? 'No se encontró el pedido o la API no está actualizada. Actualiza la página y comprueba que el backend esté reiniciado.' : e.error?.detail || e.error?.title || 'No fue posible cambiar el estado. Revisa la conexión con la API.'; this.cd.markForCheck(); } });
  }
}
