import { ChangeDetectorRef, Component, ViewChild, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CommercialCartComponent } from '../../components/commercial-cart/commercial-cart';
import { CartResult } from '../../models/commercial-cart';
import { PlatformEstimate, SaleQueryService } from '../../services/sale-query.service';

@Component({ selector: 'app-sale-create', imports: [FormsModule, RouterLink, CommercialCartComponent], templateUrl: './sale-create.html', styleUrl: '../quotes/quote-editor.scss' })
export class SaleCreateComponent {
  @ViewChild(CommercialCartComponent) cartComponent?: CommercialCartComponent;
  private api = inject(SaleQueryService); private router = inject(Router); private cd = inject(ChangeDetectorRef);
  readonly platform = inject(ActivatedRoute).snapshot.data['platform'] === true;
  platformIds: number[] | null = this.platform ? [] : null; platformLoading = this.platform; platformError = ''; estimate: PlatformEstimate | null = null; estimateError = ''; private estimateVersion = 0;
  result: CartResult | null = null; observaciones = ''; saving = false; uncertain = false; error = '';
  constructor() { if (this.platform) this.loadPlatforms(); }
  loadPlatforms() { this.platformLoading = true; this.platformError = ''; this.api.platforms().subscribe({ next: channels => { this.platformIds = channels.map(c => c.id); this.platformLoading = false; this.cd.markForCheck(); }, error: () => { this.platformError = 'No fue posible cargar las plataformas.'; this.platformLoading = false; this.cd.markForCheck(); } }); }
  cartChanged(result: CartResult | null) { this.result = result; this.estimate = null; this.estimateError = ''; const version = ++this.estimateVersion; if (this.platform && result?.esValido && result.canalVentaId) this.api.estimate(result.canalVentaId, result.total).subscribe({ next: e => { if (version === this.estimateVersion) { this.estimate = e; this.cd.markForCheck(); } }, error: () => { if (version === this.estimateVersion) { this.estimateError = 'No fue posible calcular la estimación de comisión.'; this.cd.markForCheck(); } } }); }
  money(n: number) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(n); }
  save() {
    const cart = this.cartComponent?.cart;
    if (this.saving || this.uncertain || !cart || !this.result?.esValido) return;
    this.saving = true; this.error = '';
    this.api.create({ carrito: { ...cart, fecha: cart.fecha || null, items: cart.items.map(x => ({ ...x })) }, observaciones: this.observaciones.trim() || null, tipoOrigen: this.platform ? 'Plataforma' : 'Directa' }).subscribe({
      next: sale => { this.saving = false; void this.router.navigate(['/ventas/ventas', sale.ventaId]); },
      error: (e: HttpErrorResponse) => { this.saving = false; const definitive = e.status >= 400 && e.status < 500 && e.status !== 408 && e.status !== 429; this.uncertain = !definitive; this.error = this.uncertain ? 'No se pudo confirmar si se registró la venta. Revisa el listado antes de intentar nuevamente.' : e.error?.errors ? (Object.values(e.error.errors).flat() as string[]).join(' ') : e.error?.detail || e.error?.title || 'No fue posible registrar la venta.'; this.cd.markForCheck(); }
    });
  }
}
