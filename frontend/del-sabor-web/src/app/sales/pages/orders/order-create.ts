import { ChangeDetectorRef, Component, ViewChild, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommercialCartComponent } from '../../components/commercial-cart/commercial-cart';
import { CartResult } from '../../models/commercial-cart';
import { DirectOrderRequest, OrderService } from '../../services/order.service';

@Component({ selector: 'app-order-create', imports: [FormsModule, RouterLink, CommercialCartComponent], templateUrl: './order-create.html', styleUrl: '../quotes/quote-editor.scss' })
export class OrderCreateComponent {
  @ViewChild(CommercialCartComponent) cartComponent?: CommercialCartComponent;
  private readonly api = inject(OrderService); private readonly router = inject(Router); private readonly cd = inject(ChangeDetectorRef);
  result: CartResult | null = null; fechaEntrega = ''; observaciones = ''; saving = false; error = '';
  pending: { request: DirectOrderRequest; key: string } | null = null;
  save() {
    if (this.saving) return;
    if (!this.pending) {
      const cart = this.cartComponent?.cart;
      if (!cart || !this.result?.esValido) return;
      if (!this.fechaEntrega) { this.error = 'Indica la fecha y hora de entrega.'; return; }
      this.pending = { key: crypto.randomUUID(), request: { carrito: { ...cart, fecha: cart.fecha || null, items: cart.items.map(x => ({ ...x })) }, fechaEntrega: this.fechaEntrega, observaciones: this.observaciones.trim() || null } };
    }
    this.saving = true; this.error = '';
    this.api.createDirect(this.pending.request, this.pending.key).subscribe({ next: order => { this.saving = false; void this.router.navigate(['/ventas/pedidos', order.pedidoId], { state: { created: true } }); }, error: (e: HttpErrorResponse) => { this.saving = false; const errors = e.error?.errors; if (e.status >= 400 && e.status < 500 && e.status !== 408 && e.status !== 429) this.pending = null; this.error = e.status === 404 ? 'La API en ejecución no incluye la creación de pedidos. Actualiza y reinicia el backend.' : errors ? (Object.values(errors).flat() as string[]).join(' ') : e.error?.detail || e.error?.title || (this.pending ? 'No se pudo confirmar el resultado. Reintenta el mismo envío para evitar pedidos duplicados.' : 'No fue posible crear el pedido.'); this.cd.markForCheck(); } });
  }
}
