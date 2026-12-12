import { ChangeDetectorRef, Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subject, Subscription, catchError, of, switchMap } from 'rxjs';
import { SalePage, SaleQueryService } from '../../services/sale-query.service';
import { OrderService } from '../../services/order.service';
import { OrderOptions } from '../../models/order';

@Component({ selector: 'app-sales-list', imports: [FormsModule, RouterLink], templateUrl: './sales-list.html', styleUrl: '../orders/orders.scss' })
export class SalesListComponent implements OnInit, OnDestroy {
  private api = inject(SaleQueryService); private orders = inject(OrderService); private cd = inject(ChangeDetectorRef);
  private requests = new Subject<{ filters: Record<string, string>; page: number }>(); private subscriptions = new Subscription();
  readonly emptyFilters = () => ({ search: '', estado: '', estadoFinanciero: '', origen: '', canalId: '', clienteId: '', fechaDesde: '', fechaHasta: '', sort: '' });
  filters = this.emptyFilters(); applied = this.emptyFilters(); page: SalePage | null = null; options: OrderOptions = { clientes: [], canales: [] }; error = ''; optionsError = ''; loading = true;
  ngOnInit() { this.subscriptions.add(this.requests.pipe(switchMap(r => this.api.list(r.filters, r.page, 20).pipe(catchError(() => { this.error = 'No fue posible cargar las ventas.'; return of(null); })))).subscribe(p => { this.page = p; this.loading = false; this.cd.markForCheck(); })); this.loadOptions(); this.load(1); }
  ngOnDestroy() { this.subscriptions.unsubscribe(); this.requests.complete(); }
  loadOptions() { this.optionsError = ''; this.subscriptions.add(this.orders.options().subscribe({ next: o => { this.options = o; this.cd.markForCheck(); }, error: () => { this.optionsError = 'No fue posible cargar clientes y canales.'; this.cd.markForCheck(); } })); }
  apply() { if (this.filters.fechaDesde && this.filters.fechaHasta && this.filters.fechaDesde > this.filters.fechaHasta) { this.error = 'La fecha inicial no puede ser posterior a la final.'; return; } this.applied = { ...this.filters }; this.load(1); }
  clear() { this.filters = this.emptyFilters(); this.applied = this.emptyFilters(); this.load(1); }
  load(page: number) { this.loading = true; this.error = ''; this.page = null; this.requests.next({ filters: { ...this.applied }, page }); }
  get hasFilters() { return Object.values(this.applied).some(Boolean); }
  date(value: string) { const [y, m, d] = value.slice(0, 10).split('-'); return `${d}/${m}/${y}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
  balance(value: number) { return this.money(Math.max(0, value)); }
  folio(value: string | null, id: number) { return value?.trim() || `#${id}`; }
  financial(value: string) { return value === 'SinPago' ? 'Sin pago' : value === 'PagoParcial' ? 'Pago parcial' : 'Pagado'; }
  origin(value: string) { return value === 'Cotizacion' ? 'Cotización' : value; }
}
