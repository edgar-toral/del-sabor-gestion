import { ChangeDetectorRef, Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subject, Subscription, catchError, of, switchMap } from 'rxjs';
import { QuoteOptions, QuotePage } from '../../models/quote';
import { QuoteService } from '../../services/quote.service';

@Component({ selector: 'app-quotes', imports: [FormsModule, RouterLink], templateUrl: './quotes.html', styleUrl: './quotes.scss' })
export class QuotesComponent implements OnInit, OnDestroy {
  private readonly api = inject(QuoteService); private readonly cd = inject(ChangeDetectorRef); private readonly requests = new Subject<{ filters: Record<string, string>; page: number }>(); private readonly subscriptions = new Subscription();
  readonly states = ['Borrador', 'Enviada', 'Aceptada', 'Rechazada', 'Expirada', 'Cancelada'];
  readonly emptyFilters = () => ({ search: '', estado: '', canalId: '', clienteId: '', fechaDesde: '', fechaHasta: '', eventoDesde: '', eventoHasta: '', vigencia: '', sort: '' });
  filters = this.emptyFilters(); applied = this.emptyFilters(); options: QuoteOptions = { clientes: [], canales: [] }; page: QuotePage | null = null; loading = true; error = ''; optionsError = '';
  ngOnInit() {
    this.subscriptions.add(this.requests.pipe(switchMap(request => this.api.list(request.filters, request.page, 20).pipe(catchError(() => { this.error = 'No fue posible cargar las cotizaciones. Revisa la conexión con la API.'; return of(null); })))).subscribe(page => { this.page = page; this.loading = false; this.cd.markForCheck(); }));
    this.loadOptions(); this.load(1);
  }
  loadOptions() { this.optionsError = ''; this.subscriptions.add(this.api.options().subscribe({ next: options => { this.options = options; this.cd.markForCheck(); }, error: () => { this.optionsError = 'No fue posible cargar los filtros de clientes y canales.'; this.cd.markForCheck(); } })); }
  ngOnDestroy() { this.subscriptions.unsubscribe(); this.requests.complete(); }
  apply() { if ((this.filters.fechaDesde && this.filters.fechaHasta && this.filters.fechaDesde > this.filters.fechaHasta) || (this.filters.eventoDesde && this.filters.eventoHasta && this.filters.eventoDesde > this.filters.eventoHasta)) { this.error = 'La fecha inicial no puede ser posterior a la final.'; return; } this.applied = { ...this.filters }; this.load(1); }
  clear() { this.filters = this.emptyFilters(); this.applied = this.emptyFilters(); this.load(1); }
  load(page: number) { this.loading = true; this.error = ''; this.page = null; this.requests.next({ filters: { ...this.applied }, page }); }
  get hasFilters() { return Object.values(this.applied).some(Boolean); }
  date(value: string | null) { if (!value) return '—'; const [year, month, day] = value.slice(0, 10).split('-'); return `${day}/${month}/${year}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
  folio(value: string | null, id: number) { return value?.trim() || `#${id}`; }
}
