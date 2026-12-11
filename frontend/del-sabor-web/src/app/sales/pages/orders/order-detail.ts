import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { OrderDetail } from '../../models/order';
import { OrderService } from '../../services/order.service';

@Component({ selector: 'app-order-detail', imports: [RouterLink], templateUrl: './order-detail.html', styleUrl: '../quotes/quotes.scss' })
export class OrderDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute); private readonly api = inject(OrderService); private readonly cd = inject(ChangeDetectorRef);
  order: OrderDetail | null = null; loading = true; error = ''; id = '';
  ngOnInit() { this.id = this.route.snapshot.paramMap.get('id') ?? ''; this.load(); }
  load() { this.loading = true; this.error = ''; this.api.get(this.id).subscribe({ next: result => { this.order = result; this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró el pedido.' : 'No fue posible cargar el pedido.'; this.loading = false; this.cd.markForCheck(); } }); }
  date(value: string | null) { if (!value) return '—'; const [y, m, d] = value.slice(0, 10).split('-'); const time = value.slice(11, 16); return `${d}/${m}/${y}${time && time !== '00:00' ? ' ' + time : ''}`; }
  money(value: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value); }
}
