import { ChangeDetectorRef, Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subject, Subscription, catchError, of, switchMap } from 'rxjs';
import { OrderOptions, OrderPage } from '../../models/order';
import { OrderService } from '../../services/order.service';

@Component({ selector: 'app-orders', imports: [FormsModule, RouterLink], templateUrl: './orders.html', styleUrl: './orders.scss' })
export class OrdersComponent implements OnInit, OnDestroy {
  private readonly api = inject(OrderService); private readonly cd = inject(ChangeDetectorRef); private readonly requests = new Subject<{ filters: Record<string, string>; page: number }>(); private readonly subscriptions = new Subscription();
  readonly states = ['Pendiente', 'Confirmado', 'Programado', 'EnProduccion', 'Listo', 'Entregado', 'Cancelado'];
  readonly quickFilters = [{ value: '', label: 'Todos' }, { value: 'Hoy', label: 'Hoy' }, { value: 'Manana', label: 'Mañana' }, { value: 'Proximos', label: 'Próximos' }, { value: 'Atrasados', label: 'Atrasados' }];
  readonly emptyFilters = () => ({ search: '', estado: '', canalId: '', clienteId: '', fechaDesde: '', fechaHasta: '', entregaDesde: '', entregaHasta: '', operativo: '', sort: '' });
  filters = this.emptyFilters(); applied = this.emptyFilters(); options: OrderOptions = { clientes: [], canales: [] }; page: OrderPage | null = null; loading = true; error = ''; optionsError = '';
  ngOnInit() { this.subscriptions.add(this.requests.pipe(switchMap(request => this.api.list(request.filters, request.page, 20).pipe(catchError(() => { this.error = 'No fue posible cargar los pedidos. Revisa la conexión con la API.'; return of(null); })))).subscribe(page => { this.page = page; this.loading = false; this.cd.markForCheck(); })); this.loadOptions(); this.load(1); }
  ngOnDestroy() { this.subscriptions.unsubscribe(); this.requests.complete(); }
  loadOptions() { this.optionsError = ''; this.subscriptions.add(this.api.options().subscribe({ next: options => { this.options = options; this.cd.markForCheck(); }, error: () => { this.optionsError = 'No fue posible cargar los filtros de clientes y canales.'; this.cd.markForCheck(); } })); }
  apply() { if ((this.filters.fechaDesde && this.filters.fechaHasta && this.filters.fechaDesde > this.filters.fechaHasta) || (this.filters.entregaDesde && this.filters.entregaHasta && this.filters.entregaDesde > this.filters.entregaHasta)) { this.error = 'La fecha inicial no puede ser posterior a la final.'; return; } this.applied = { ...this.filters }; this.load(1); }
  quick(value: string) { this.filters.operativo = value; this.apply(); }
  clear() { this.filters = this.emptyFilters(); this.applied = this.emptyFilters(); this.load(1); }
  load(page: number) { this.loading = true; this.error = ''; this.page = null; this.requests.next({ filters: { ...this.applied }, page }); }
  get hasFilters() { return Object.values(this.applied).some(Boolean); }
  date(value: string | null, showTime = false) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); const time = value.slice(11, 16); return `${d}/${m}/${y}${showTime && time ? ' ' + time : ''}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
  state(value: string) { return value === 'EnProduccion' ? 'En producción' : value; }
  folio(value: string | null, id: number) { return value?.trim() || `#${id}`; }
}
