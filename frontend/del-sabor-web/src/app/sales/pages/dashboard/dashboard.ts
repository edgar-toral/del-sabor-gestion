import { HttpClient, HttpParams } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Subject, Subscription, catchError, of, switchMap } from 'rxjs';

interface Dashboard { periodo: { desde: string; hasta: string }; ventas: { cantidad: number; total: number; cobrado: number; saldo: number }; financiero: { sinPago: number; parcial: number; pagado: number }; pedidos: { pendientes: number; hoy: number; atrasados: number; listos: number }; cotizaciones: { borradores: number; enviadas: number; aceptadas: number; expiradas: number; abiertas: number; porVencer: number }; canales: { canalId: number; nombre: string; cantidad: number; total: number }[]; origenes: { origen: string; cantidad: number }[]; ventasRecientes: { ventaId: number; folio: string | null; cliente: string | null; origen: string; canal: string; fecha: string; total: number; pagado: number; saldo: number }[]; proximosPedidos: { pedidoId: number; folio: string | null; cliente: string | null; entrega: string; estado: string; total: number }[]; cotizacionesRecientes: { cotizacionId: number; folio: string | null; cliente: string | null; estado: string; total: number; vigencia: string | null }[]; }
@Component({ selector: 'app-sales-dashboard', imports: [FormsModule, RouterLink], templateUrl: './dashboard.html', styleUrl: './dashboard.scss' })
export class SalesDashboardComponent implements OnInit, OnDestroy {
  private http = inject(HttpClient); private cd = inject(ChangeDetectorRef); private changes = new Subject<HttpParams>(); private subscription = new Subscription();
  period = 'hoy'; desde = ''; hasta = ''; data: Dashboard | null = null; loading = true; error = '';
  ngOnInit() { this.subscription.add(this.changes.pipe(switchMap(params => this.http.get<Dashboard>('/api/ventas/dashboard', { params }).pipe(catchError(() => { this.error = 'No fue posible cargar el dashboard. Revisa la conexión con la API.'; return of(null); })))).subscribe(d => { this.data = d; this.loading = false; this.cd.markForCheck(); })); this.load(); }
  ngOnDestroy() { this.subscription.unsubscribe(); this.changes.complete(); }
  load() { if (this.period === 'personalizado' && (!this.desde || !this.hasta || this.desde > this.hasta)) { this.error = 'Indica un rango de fechas válido.'; return; } this.loading = true; this.error = ''; this.data = null; let params = new HttpParams().set('period', this.period); if (this.period === 'personalizado') params = params.set('dateFrom', this.desde).set('dateTo', this.hasta); this.changes.next(params); }
  money(v: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(v); }
  date(value: string | null, time = false) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); return `${d}/${m}/${y}${time && value.length > 10 ? ' ' + value.slice(11, 16) : ''}`; }
  label(value: string) { return value === 'Cotizacion' ? 'Cotización' : value === 'EnProduccion' ? 'En producción' : value; }
}
