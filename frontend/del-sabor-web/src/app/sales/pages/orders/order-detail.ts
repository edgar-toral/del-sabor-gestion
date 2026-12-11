import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { OrderDetail } from '../../models/order';
import { OrderService } from '../../services/order.service';

@Component({ selector: 'app-order-detail', imports: [RouterLink], templateUrl: './order-detail.html', styleUrl: './orders.scss' })
export class OrderDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute); private readonly api = inject(OrderService); private readonly cd = inject(ChangeDetectorRef);
  order: OrderDetail | null = null; loading = true; error = ''; id = '';
  action: 'Confirmado' | 'Programado' | 'EnProduccion' | 'Listo' | 'Entregado' | 'Cancelado' | null = null; changing = false; actionError = ''; feedback = '';
  created = !!inject(Router).getCurrentNavigation()?.extras.state?.['created'];
  ngOnInit() { this.id = this.route.snapshot.paramMap.get('id') ?? ''; this.load(); }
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
