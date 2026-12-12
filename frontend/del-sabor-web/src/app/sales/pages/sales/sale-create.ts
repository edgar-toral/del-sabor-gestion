import { ChangeDetectorRef, Component, ViewChild, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommercialCartComponent } from '../../components/commercial-cart/commercial-cart';
import { CartResult } from '../../models/commercial-cart';
import { SaleQueryService } from '../../services/sale-query.service';

@Component({ selector: 'app-sale-create', imports: [FormsModule, RouterLink, CommercialCartComponent], templateUrl: './sale-create.html', styleUrl: '../quotes/quote-editor.scss' })
export class SaleCreateComponent {
  @ViewChild(CommercialCartComponent) cartComponent?: CommercialCartComponent;
  private api = inject(SaleQueryService); private router = inject(Router); private cd = inject(ChangeDetectorRef);
  result: CartResult | null = null; observaciones = ''; saving = false; uncertain = false; error = '';
  save() {
    const cart = this.cartComponent?.cart;
    if (this.saving || this.uncertain || !cart || !this.result?.esValido) return;
    this.saving = true; this.error = '';
    this.api.create({ carrito: { ...cart, fecha: cart.fecha || null, items: cart.items.map(x => ({ ...x })) }, observaciones: this.observaciones.trim() || null }).subscribe({
      next: sale => { this.saving = false; void this.router.navigate(['/ventas/ventas', sale.ventaId]); },
      error: (e: HttpErrorResponse) => { this.saving = false; const definitive = e.status >= 400 && e.status < 500 && e.status !== 408 && e.status !== 429; this.uncertain = !definitive; this.error = this.uncertain ? 'No se pudo confirmar si se registró la venta. Revisa el listado antes de intentar nuevamente.' : e.error?.errors ? (Object.values(e.error.errors).flat() as string[]).join(' ') : e.error?.detail || e.error?.title || 'No fue posible registrar la venta.'; this.cd.markForCheck(); }
    });
  }
}
