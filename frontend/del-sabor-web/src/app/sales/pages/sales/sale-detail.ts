import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PaymentSummary } from '../../services/order-payment.service';
import { OrderPaymentService, PaymentRequest } from '../../services/order-payment.service';
import { PlatformEstimate, SaleQueryService } from '../../services/sale-query.service';
import { FormsModule } from '@angular/forms';

interface SaleDetail { ventaId: number; folio: string | null; fechaVenta: string; estado: string; cliente: string | null; canal: string; usuario: string | null; observaciones: string | null; tipoOrigen: string; pedidoId: number | null; pedidoFolio: string | null; cotizacionId: number | null; cotizacionFolio: string | null; subtotal: number; descuentoPromocion: number; descuentoManual: number; otrosCargos: number; total: number; saldoReal: number; estimacionPlataforma: PlatformEstimate | null; resumenPago: PaymentSummary; items: { ventaDetalleId: number; productoId: number; precioProductoId: number | null; promocionId: number | null; promocionNombreActual: string | null; descripcion: string | null; cantidad: number; precioReferencia: number | null; precioUnitario: number; importeBruto: number; descuentoPromocion: number; descuentoManual: number; totalLinea: number; motivoAjustePrecio: string | null; personalizacion: string | null; observaciones: string | null }[]; pagos: { pagoClienteId: number; fechaPago: string; tipoPago: string; medioPago: string; monto: number; referencia: string | null; observaciones: string | null; usuario: string | null }[]; }
@Component({ selector: 'app-sale-detail', imports: [RouterLink, FormsModule], templateUrl: './sale-detail.html', styleUrl: '../orders/orders.scss' })
export class SaleDetailComponent implements OnInit {
  private http = inject(HttpClient); private route = inject(ActivatedRoute); private cd = inject(ChangeDetectorRef);
  private payments = inject(OrderPaymentService); private sales = inject(SaleQueryService);
  sale: SaleDetail | null = null; error = ''; loading = true;
  paymentOpen = false; paymentSaving = false; paymentError = ''; feedback = ''; uncertain = false; methods: { id: number; nombre: string }[] = [];
  statusAction: 'Completada' | 'Cancelada' | null = null; statusSaving = false; statusError = '';
  payment: PaymentRequest = { medioPagoId: 0, tipoPago: 'PagoVenta', monto: 0, fechaPago: '', referencia: null, observaciones: null };
  ngOnInit() { this.load(); }
  load() { this.loading = true; this.error = ''; const id = this.route.snapshot.paramMap.get('id') ?? ''; this.http.get<SaleDetail>(`/api/ventas/ventas/${encodeURIComponent(id)}`).subscribe({ next: s => { this.sale = s; this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró la venta.' : 'No fue posible cargar la venta.'; this.loading = false; this.cd.markForCheck(); } }); }
  money(n: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(n); }
  date(value: string) { const [y, m, d] = value.slice(0, 10).split('-'); return `${d}/${m}/${y}`; }
  financialLabel(s: string) { return s === 'SinPago' ? 'Sin pago' : s === 'PagoParcial' ? 'Pago parcial' : 'Pagado'; }
  openStatus(next: 'Completada' | 'Cancelada') { this.statusAction = next; this.statusError = ''; this.feedback = ''; }
  confirmStatus() {
    if (!this.sale || !this.statusAction || this.statusSaving) return;
    this.statusSaving = true; this.statusError = '';
    this.sales.changeStatus(String(this.sale.ventaId), this.statusAction).subscribe({ next: result => { this.statusSaving = false; this.statusAction = null; this.feedback = `Venta marcada como ${result.estadoActual.toLocaleLowerCase('es')}.`; this.load(); }, error: (e: HttpErrorResponse) => { this.statusSaving = false; this.statusError = e.error?.detail || e.error?.title || 'No fue posible cambiar el estado de la venta.'; this.cd.markForCheck(); } });
  }
  openPayment(liquidate = false) {
    if (!this.sale || this.uncertain) return;
    const date = new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit' }).format(new Date());
    this.payment = { medioPagoId: 0, tipoPago: liquidate ? 'Liquidacion' : this.sale.resumenPago.totalPagado > 0 ? 'Abono' : 'PagoVenta', monto: liquidate ? this.sale.resumenPago.saldoPendiente : 0, fechaPago: date + 'T12:00', referencia: null, observaciones: null };
    this.paymentOpen = true; this.paymentError = ''; this.feedback = ''; this.methods = [];
    this.payments.methods().subscribe({ next: m => { this.methods = m; this.cd.markForCheck(); }, error: () => { this.paymentError = 'No fue posible cargar los medios de pago.'; this.cd.markForCheck(); } });
  }
  typeChanged() { if (this.payment.tipoPago === 'Liquidacion' && this.sale) this.payment.monto = this.sale.resumenPago.saldoPendiente; }
  savePayment() {
    if (!this.sale || this.paymentSaving || this.uncertain) return;
    if (!this.payment.medioPagoId || !this.payment.fechaPago || !this.payment.monto || this.payment.monto <= 0 || Math.abs(Math.round(this.payment.monto * 100) - this.payment.monto * 100) > 0.000001) { this.paymentError = 'Selecciona medio y fecha, e indica un monto mayor que cero con hasta dos decimales.'; return; }
    if (this.payment.monto > this.sale.resumenPago.saldoPendiente) { this.paymentError = `El pago excede el saldo pendiente de ${this.money(this.sale.resumenPago.saldoPendiente)}.`; return; }
    this.paymentSaving = true; this.paymentError = '';
    this.sales.createPayment(String(this.sale.ventaId), this.payment).subscribe({ next: () => { this.paymentSaving = false; this.paymentOpen = false; this.feedback = 'Pago registrado correctamente.'; this.load(); }, error: (e: HttpErrorResponse) => { this.paymentSaving = false; this.uncertain = e.status === 0 || e.status === 408 || e.status === 429 || e.status >= 500; this.paymentError = this.uncertain ? 'No se pudo confirmar el registro. Actualiza el detalle y revisa el historial antes de intentar nuevamente.' : Object.values(e.error?.errors ?? {}).flat().join(' ') || e.error?.detail || e.error?.title || 'No fue posible registrar el pago.'; this.cd.markForCheck(); } });
  }
}
