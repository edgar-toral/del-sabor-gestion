import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { OrderSummary, QuoteDetail } from '../../models/quote';
import { QuoteService } from '../../services/quote.service';
import { OrderService } from '../../services/order.service';

@Component({ selector: 'app-quote-detail', imports: [RouterLink, FormsModule], templateUrl: './quote-detail.html', styleUrl: './quotes.scss' })
export class QuoteDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute); private readonly api = inject(QuoteService); private readonly cd = inject(ChangeDetectorRef);
  private readonly orders = inject(OrderService); private readonly router = inject(Router);
  detail: QuoteDetail | null = null; loading = true; error = ''; id = '';
  action: 'Enviada' | 'Aceptada' | 'Rechazada' | 'Cancelada' | null = null; reason = ''; changing = false; actionError = ''; feedback = '';
  creatingOrder = false; confirmOrder = false; deliveryDate = ''; orderError = ''; existingOrder: OrderSummary | null = null;
  confirmSale = false; creatingSale = false; saleError = ''; existingSale: { ventaId: number; folio: string | null } | null = null; saleOrder: OrderSummary | null = null;
  ngOnInit() { this.id = this.route.snapshot.paramMap.get('id') ?? ''; this.load(); }
  load() { this.loading = true; this.error = ''; this.api.get(this.id).subscribe({ next: result => { this.detail = result; this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró la cotización.' : 'No fue posible cargar la cotización.'; this.loading = false; this.cd.markForCheck(); } }); }
  date(value: string | null) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); return `${d}/${m}/${y}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
  requestAction(action: 'Enviada' | 'Aceptada' | 'Rechazada' | 'Cancelada') { this.action = action; this.reason = ''; this.actionError = ''; this.feedback = ''; }
  confirmAction() {
    if (!this.action || this.changing) return;
    this.changing = true; this.actionError = '';
    this.api.changeStatus(this.id, this.action, this.action === 'Rechazada' ? this.reason.trim() || null : null).subscribe({ next: r => { this.changing = false; this.action = null; this.feedback = `Cotización marcada como ${r.estadoActual.toLocaleLowerCase('es')}.`; this.load(); }, error: (e: HttpErrorResponse) => { this.changing = false; this.actionError = e.status === 404 ? 'No se encontró la cotización o la API no está actualizada. Actualiza la página y comprueba que el backend esté reiniciado.' : e.error?.detail || e.error?.title || 'No fue posible cambiar el estado de la cotización. Revisa la conexión con la API.'; this.cd.markForCheck(); } });
  }
  createOrder() {
    if (this.creatingOrder) return; this.creatingOrder = true; this.orderError = ''; this.existingOrder = null;
    this.orders.createFromQuote(this.id, this.deliveryDate || null).subscribe({ next: result => { this.creatingOrder = false; this.confirmOrder = false; void this.router.navigate(['/ventas/pedidos', result.pedidoId]); }, error: (e: HttpErrorResponse) => { this.creatingOrder = false; this.existingOrder = e.error?.pedido ?? null; this.orderError = this.existingOrder ? `Esta cotización ya generó el pedido ${this.existingOrder.folio || '#' + this.existingOrder.pedidoId}.` : e.error?.detail || e.error?.title || 'No fue posible crear el pedido.'; this.cd.markForCheck(); } });
  }
  createSale() {
    if (this.creatingSale) return; this.creatingSale = true; this.saleError = ''; this.existingSale = null; this.saleOrder = null;
    this.api.createSale(this.id).subscribe({ next: result => { this.creatingSale = false; this.confirmSale = false; void this.router.navigate(['/ventas/ventas', result.ventaId]); }, error: (e: HttpErrorResponse) => { this.creatingSale = false; this.existingSale = e.error?.venta ?? null; this.saleOrder = e.error?.pedido ?? null; this.saleError = e.error?.detail || e.error?.title || 'No fue posible crear la venta. Actualiza la cotización para comprobar si ya fue generada.'; this.cd.markForCheck(); } });
  }
}
