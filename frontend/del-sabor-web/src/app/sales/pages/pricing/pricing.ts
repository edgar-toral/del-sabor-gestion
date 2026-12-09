import { Component, ChangeDetectorRef, inject, OnInit } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize, forkJoin } from 'rxjs';
import { Price, PriceLookups, PriceRequest, PriceType, PriceResolveRequest, PriceResolveResult } from '../../models/price';
import { PricingService } from '../../services/pricing.service';

@Component({ selector: 'app-pricing', imports: [FormsModule, CurrencyPipe], templateUrl: './pricing.html', styleUrl: './pricing.scss' })
export class PricingComponent implements OnInit {
  private readonly api = inject(PricingService); private readonly cd = inject(ChangeDetectorRef);
  readonly types: PriceType[] = ['Base', 'Cliente', 'Canal', 'Volumen', 'Especial'];
  prices: Price[] = []; options: PriceLookups = { productos: [], clientes: [], canales: [] };
  filters = { search: '', productoId: '', tipo: '', clienteId: '', canalId: '', active: '', vigente: '' };
  loading = false; saving = false; error = ''; formError = ''; feedback = ''; warning = ''; showForm = false; editing: Price | null = null;
  form: PriceRequest = this.empty();
  testForm: PriceResolveRequest = { productoId: null, clienteId: null, canalVentaId: null, cantidad: 1, fecha: null };
  testResult: PriceResolveResult | null = null; testError = ''; resolving = false;
  private today(): string { return new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit' }).format(new Date()); }
  private empty(): PriceRequest { return { productoId: null, clienteId: null, canalVentaId: null, tipoPrecio: 'Base', cantidadMinima: null, cantidadMaxima: null, precio: null, fechaInicio: this.today(), fechaFin: null, prioridad: 100, motivo: null }; }
  ngOnInit() { this.load(); }
  resolvePrice() {
    const r = this.testForm; this.testResult = null; this.testError = '';
    if (!r.productoId) { this.testError = 'Selecciona un producto.'; return; }
    if (r.cantidad === null || !Number.isFinite(r.cantidad) || r.cantidad <= 0) { this.testError = 'La cantidad debe ser mayor que cero.'; return; }
    this.resolving = true; const payload = { ...r, fecha: r.fecha || null };
    this.api.resolve(payload).pipe(finalize(() => { this.resolving = false; this.cd.markForCheck(); })).subscribe({ next: result => { if (JSON.stringify(payload) === JSON.stringify({ ...this.testForm, fecha: this.testForm.fecha || null })) this.testResult = result; }, error: () => this.testError = 'No fue posible calcular el precio. Revisa los datos e inténtalo nuevamente.' });
  }
  load() { this.loading = true; this.error = ''; this.testResult = null; forkJoin({ prices: this.api.list(this.filters), options: this.api.lookups() }).pipe(finalize(() => { this.loading = false; this.cd.markForCheck(); })).subscribe({ next: data => { this.prices = data.prices; this.options = data.options; }, error: () => this.error = 'No fue posible cargar las reglas. Comprueba la conexión e inténtalo de nuevo.' }); }
  open(price?: Price) { this.editing = price ?? null; this.formError = ''; this.warning = ''; this.feedback = ''; this.form = price ? { productoId: price.productoId, clienteId: price.clienteId, canalVentaId: price.canalVentaId, tipoPrecio: price.tipoPrecio, cantidadMinima: price.cantidadMinima, cantidadMaxima: price.cantidadMaxima, precio: price.precio, fechaInicio: price.fechaInicio.slice(0, 10), fechaFin: price.fechaFin?.slice(0, 10) ?? null, prioridad: price.prioridad, motivo: price.motivo } : this.empty(); this.showForm = true; }
  save() {
    const r = this.form;
    if (!r.productoId) this.formError = 'Selecciona un producto.';
    else if (r.precio === null || !Number.isFinite(r.precio) || r.precio < 0 || r.precio > 9999999999999999 || Math.abs(r.precio * 100 - Math.round(r.precio * 100)) > 1e-7) this.formError = 'El precio debe ser mayor o igual a cero y tener hasta dos decimales.';
    else if (r.tipoPrecio === 'Cliente' && !r.clienteId) this.formError = 'Selecciona un cliente.';
    else if (r.tipoPrecio === 'Canal' && !r.canalVentaId) this.formError = 'Selecciona un canal.';
    else if (r.tipoPrecio === 'Base' && (r.clienteId !== null || r.canalVentaId !== null)) this.formError = 'El precio base no debe limitarse a cliente o canal. Quita esas condiciones o elige otro tipo.';
    else if (r.tipoPrecio === 'Especial' && !r.motivo?.trim()) this.formError = 'Escribe el motivo del precio especial.';
    else if ((r.tipoPrecio === 'Volumen' && r.cantidadMinima === null) || (r.cantidadMinima !== null && r.cantidadMinima <= 0) || (r.cantidadMaxima !== null && (r.cantidadMinima === null || r.cantidadMaxima < r.cantidadMinima))) this.formError = 'Indica un rango de cantidades válido.';
    else if ([r.cantidadMinima, r.cantidadMaxima].some(value => value !== null && (!Number.isFinite(value) || value > 99999999999999 || Math.abs(value * 10000 - Math.round(value * 10000)) > 1e-6))) this.formError = 'Las cantidades admiten hasta cuatro decimales.';
    else if (!r.fechaInicio || (r.fechaFin && r.fechaFin < r.fechaInicio)) this.formError = 'Revisa las fechas de vigencia.';
    else if (!Number.isInteger(r.prioridad) || r.prioridad <= 0 || r.prioridad > 2147483647) this.formError = 'La prioridad debe ser un número entero mayor que cero.';
    else { this.formError = ''; this.saving = true; const payload = { ...r, fechaFin: r.fechaFin || null, motivo: r.motivo?.trim() || null }; this.api.save(payload, this.editing?.precioProductoId).pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: result => { this.showForm = false; this.feedback = 'Regla guardada correctamente.'; this.warning = result.posibleSolapamiento ? 'Existe otra regla activa que podría coincidir con esta vigencia y rango. Revisa ambas reglas.' : ''; this.load(); }, error: (e: HttpErrorResponse) => { const errors = e.error?.errors; this.formError = errors ? (Object.values(errors).flat() as string[]).join(' ') : 'No fue posible guardar la regla. Revisa los datos e inténtalo nuevamente.'; } }); }
  }
  setActive(price: Price) { if (price.activo && !window.confirm('¿Desactivar esta regla? Se conservará su historial.')) return; this.saving = true; this.api.status(price.precioProductoId, !price.activo).pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: () => { this.feedback = price.activo ? 'Regla desactivada.' : 'Regla activada.'; this.warning = ''; this.load(); }, error: () => this.error = 'No fue posible cambiar el estado de la regla.' }); }
}
