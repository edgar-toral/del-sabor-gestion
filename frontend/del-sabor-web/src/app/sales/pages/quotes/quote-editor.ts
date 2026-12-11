import { ChangeDetectorRef, Component, OnInit, ViewChild, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { CommercialCartComponent } from '../../components/commercial-cart/commercial-cart';
import { CartRequest, CartResult } from '../../models/commercial-cart';
import { QuoteDetail } from '../../models/quote';
import { QuoteService } from '../../services/quote.service';

@Component({ selector: 'app-quote-editor', imports: [FormsModule, RouterLink, CommercialCartComponent], templateUrl: './quote-editor.html', styleUrl: './quote-editor.scss' })
export class QuoteEditorComponent implements OnInit {
  @ViewChild(CommercialCartComponent) cartComponent?: CommercialCartComponent;
  private readonly api = inject(QuoteService); private readonly route = inject(ActivatedRoute); private readonly router = inject(Router); private readonly cd = inject(ChangeDetectorRef);
  id = this.route.snapshot.paramMap.get('id'); loading = !!this.id; saving = false; error = ''; initialCart: CartRequest | null = null; snapshot: CartResult | null = null; result: CartResult | null = null;
  vigenciaHasta = ''; fechaEvento = ''; tipoEvento = ''; observaciones = ''; extraCharges = 0;
  ngOnInit() { if (this.id) this.load(); }
  load() { this.loading = true; this.error = ''; this.api.get(this.id!).subscribe({ next: detail => { if (detail.cotizacion.estado !== 'Borrador') { this.error = 'Solo se pueden editar cotizaciones en borrador.'; this.loading = false; this.cd.markForCheck(); return; } this.loadSnapshot(detail); this.loading = false; this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.error = e.status === 404 ? 'No se encontró la cotización.' : 'No fue posible cargar la cotización.'; this.loading = false; this.cd.markForCheck(); } }); }
  private loadSnapshot(d: QuoteDetail) {
    const q = d.cotizacion; this.vigenciaHasta = q.vigenciaHasta?.slice(0, 10) ?? ''; this.fechaEvento = q.fechaEvento?.slice(0, 10) ?? ''; this.tipoEvento = q.tipoEvento ?? ''; this.observaciones = d.observaciones ?? ''; this.extraCharges = q.otrosCargos;
    this.initialCart = { clienteId: q.clienteId, canalVentaId: q.canalVentaId, fecha: q.fechaCotizacion.slice(0, 10), items: d.items.map(x => ({ productoId: x.productoId, cantidad: x.cantidad, esPrecioManual: !!x.motivoAjustePrecio || x.precioReferencia === null || x.precioReferencia !== x.precioUnitario, precioUnitario: x.precioUnitario, motivoPrecio: x.motivoAjustePrecio ?? '', descuentoManual: x.descuentoManual, motivoDescuento: '', personalizacion: x.personalizacion ?? '', notas: x.observaciones ?? '' })) };
    this.snapshot = { clienteId: q.clienteId, canalVentaId: q.canalVentaId, fecha: q.fechaCotizacion.slice(0, 10), esValido: false, totalesCompletos: true, errores: [], subtotal: q.subtotal, descuentoPromocion: q.descuentoPromocion, descuentoManual: q.descuentoManual, otrosCargos: q.otrosCargos, total: q.total, items: d.items.map(x => ({ productoId: x.productoId, producto: x.descripcion, categoriaId: null, cantidad: x.cantidad, precioSugerido: x.precioReferencia, precioUnitario: x.precioUnitario, precioReglaId: x.precioProductoId, tipoPrecio: null, esPrecioManual: !!x.motivoAjustePrecio || x.precioReferencia === null || x.precioReferencia !== x.precioUnitario, motivoPrecio: x.motivoAjustePrecio, importeBruto: x.importeBruto, descuentoPromocion: x.descuentoPromocion, descuentoManual: x.descuentoManual, motivoDescuento: null, importeNeto: x.totalLinea, promociones: x.promocionId === null ? [] : [{ promocionId: x.promocionId, nombre: x.promocion ?? 'Promoción', descuento: x.descuentoPromocion }], personalizacion: x.personalizacion, notas: x.observaciones, errores: [] })) };
  }
  save() {
    const cart = this.cartComponent?.cart; if (!cart || !this.result?.esValido || this.saving) return;
    if (this.vigenciaHasta && cart.fecha && this.vigenciaHasta < cart.fecha) { this.error = 'La vigencia no puede ser anterior a la fecha de cotización.'; return; }
    this.error = ''; this.saving = true;
    this.api.save({ carrito: { ...cart, fecha: cart.fecha || null, items: cart.items.map(x => ({ ...x })) }, vigenciaHasta: this.vigenciaHasta || null, fechaEvento: this.fechaEvento || null, tipoEvento: this.tipoEvento || null, observaciones: this.observaciones || null }, this.id ?? undefined).subscribe({ next: saved => { this.saving = false; void this.router.navigate(['/ventas/cotizaciones', saved.cotizacionId]); }, error: (e: HttpErrorResponse) => { const errors = e.error?.errors; this.error = e.status === 404 && !this.id ? 'La API en ejecución no incluye el guardado de cotizaciones. Actualiza y reinicia el backend.' : errors ? (Object.values(errors).flat() as string[]).join(' ') : e.error?.detail || e.error?.title || 'No fue posible guardar la cotización. Revisa la conexión con la API.'; this.saving = false; this.cd.markForCheck(); } });
  }
}
