import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize, forkJoin } from 'rxjs';
import { EvaluationItem, EvaluationResult, Promotion, PromotionOption, PromotionOptions, PromotionRequest, PromotionType } from '../../models/promotion';
import { PromotionService } from '../../services/promotion.service';

@Component({ selector: 'app-promotions', imports: [FormsModule], templateUrl: './promotions.html', styleUrl: './promotions.scss' })
export class PromotionsComponent implements OnInit {
  private readonly api = inject(PromotionService); private readonly cd = inject(ChangeDetectorRef);
  readonly types: PromotionType[] = ['Porcentaje', 'MontoFijo', 'PrecioFijo', 'NxM'];
  readonly days = [{ id: 1, short: 'Lun', name: 'Lunes' }, { id: 2, short: 'Mar', name: 'Martes' }, { id: 3, short: 'Mié', name: 'Miércoles' }, { id: 4, short: 'Jue', name: 'Jueves' }, { id: 5, short: 'Vie', name: 'Viernes' }, { id: 6, short: 'Sáb', name: 'Sábado' }, { id: 7, short: 'Dom', name: 'Domingo' }];
  options: PromotionOptions = { productos: [], categorias: [], canales: [] }; promotions: Promotion[] = [];
  filters = { search: '', tipo: '', estado: '', canalId: '', categoriaId: '' };
  loading = false; saving = false; optionsReady = false; error = ''; formError = ''; feedback = ''; showForm = false; editing: Promotion | null = null; confirmItem: Promotion | null = null; productSearch = '';
  form: PromotionRequest = this.empty();
  showEvaluation = false; evaluating = false; evaluationError = ''; evaluationResult: EvaluationResult | null = null;
  evaluation: { canalVentaId: number | null; fecha: string; items: EvaluationItem[] } = { canalVentaId: null, fecha: '', items: [{ productoId: null, cantidad: 1, precioUnitario: 0 }] };
  evaluate() {
    const items = this.evaluation.items;
    if (!items.length || items.some(x => !x.productoId || !Number.isInteger(x.cantidad) || x.cantidad < 1 || x.cantidad > 10000 || x.precioUnitario === null || !Number.isFinite(x.precioUnitario) || x.precioUnitario < 0 || x.precioUnitario > 1000000000 || Math.abs(x.precioUnitario * 100 - Math.round(x.precioUnitario * 100)) > 1e-7) || items.reduce((sum, x) => sum + x.cantidad, 0) > 10000) { this.evaluationError = 'Selecciona productos activos, cantidades enteras positivas y precios válidos con hasta dos decimales (máximo 10 000 unidades).'; return; }
    this.evaluationError = ''; this.evaluationResult = null; this.evaluating = true;
    this.api.evaluate({ ...this.evaluation, fecha: this.evaluation.fecha || null }).pipe(finalize(() => { this.evaluating = false; this.cd.markForCheck(); })).subscribe({ next: result => this.evaluationResult = result, error: (e: HttpErrorResponse) => { const errors = e.error?.errors; this.evaluationError = errors ? (Object.values(errors).flat() as string[]).join(' ') : 'No fue posible evaluar la promoción. Inténtalo nuevamente.'; } });
  }
  private today(): string { return new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit' }).format(new Date()); }
  private empty(): PromotionRequest { const today = this.today(); return { nombre: '', descripcion: null, tipoPromocion: 'Porcentaje', porcentajeDescuento: null, montoDescuento: null, precioFijo: null, cantidadLleva: null, cantidadPaga: null, reglaBeneficio: null, agrupacionNxM: null, fechaInicio: today, fechaFin: today, prioridad: 100, productoIds: [], categoriaIds: [], canalIds: [], diasSemana: this.days.map(day => day.id) }; }
  ngOnInit() { this.load(); }
  load() { this.loading = true; this.optionsReady = false; this.error = ''; forkJoin({ promotions: this.api.list(this.filters), options: this.api.options() }).pipe(finalize(() => { this.loading = false; this.cd.markForCheck(); })).subscribe({ next: data => { this.promotions = data.promotions; this.options = data.options; this.optionsReady = true; }, error: () => this.error = 'No fue posible cargar las promociones y sus opciones. Comprueba que la API esté actualizada y disponible, y vuelve a intentarlo.' }); }
  open(item?: Promotion) { if (!this.optionsReady) return; this.editing = item ?? null; this.formError = ''; this.feedback = ''; this.productSearch = ''; this.form = item ? { nombre: item.nombre, descripcion: item.descripcion, tipoPromocion: item.tipoPromocion, porcentajeDescuento: item.porcentajeDescuento, montoDescuento: item.montoDescuento, precioFijo: item.precioFijo, cantidadLleva: item.cantidadLleva, cantidadPaga: item.cantidadPaga, reglaBeneficio: item.reglaBeneficio, agrupacionNxM: item.agrupacionNxM, fechaInicio: item.fechaInicio.slice(0, 10), fechaFin: item.fechaFin.slice(0, 10), prioridad: item.prioridad, productoIds: item.productos.map(x => x.id), categoriaIds: item.categorias.map(x => x.id), canalIds: item.canales.map(x => x.id), diasSemana: [...item.diasSemana] } : this.empty(); this.showForm = true; }
  changeType() { this.form.porcentajeDescuento = null; this.form.montoDescuento = null; this.form.precioFijo = null; this.form.cantidadLleva = null; this.form.cantidadPaga = null; this.form.reglaBeneficio = this.form.tipoPromocion === 'NxM' ? 'MenorPrecio' : null; this.form.agrupacionNxM = this.form.tipoPromocion === 'NxM' ? 'ProductosElegibles' : null; }
  changeBenefit() { if (this.form.reglaBeneficio !== 'PrecioFijo') this.form.precioFijo = null; }
  toggle(ids: number[], id: number, checked: boolean) { if (checked && !ids.includes(id)) ids.push(id); else if (!checked) { const index = ids.indexOf(id); if (index >= 0) ids.splice(index, 1); } }
  toggleDay(id: number, checked: boolean) { this.toggle(this.form.diasSemana, id, checked); }
  dayLabels(ids: number[]) { return ids.length === 0 ? 'Ningún día' : ids.length === 7 ? 'Todos los días' : this.days.filter(day => ids.includes(day.id)).map(day => day.short).join(', '); }
  visible(items: PromotionOption[], selected: number[], search = '') { const term = search.trim().toLocaleLowerCase('es'); return items.filter(x => (x.activo || selected.includes(x.id)) && (x.nombre.toLocaleLowerCase('es').includes(term) || selected.includes(x.id))); }
  names(items: PromotionOption[], ids: number[]) { return items.filter(x => ids.includes(x.id)).map(x => x.nombre).join(', ') || '—'; }
  scope(p: Promotion) { return [...p.productos.map(x => x.nombre), ...p.categorias.map(x => x.nombre)].join(', ') || 'Sin alcance'; }
  benefit(p: Pick<PromotionRequest, 'tipoPromocion' | 'porcentajeDescuento' | 'montoDescuento' | 'precioFijo' | 'cantidadLleva' | 'cantidadPaga' | 'reglaBeneficio'>) { switch (p.tipoPromocion) { case 'Porcentaje': return `${p.porcentajeDescuento ?? '—'}% de descuento`; case 'MontoFijo': return `$${p.montoDescuento ?? '—'} de descuento`; case 'PrecioFijo': return `Precio fijo $${p.precioFijo ?? '—'}`; case 'NxM': return `${p.cantidadLleva ?? '—'}x${p.cantidadPaga ?? '—'} · ${p.reglaBeneficio ?? '—'}${p.reglaBeneficio === 'PrecioFijo' ? ' $' + (p.precioFijo ?? '—') : ''}`; } }
  save() {
    const f = this.form; const money = (x: number | null, allowZero: boolean) => x !== null && Number.isFinite(x) && (allowZero ? x >= 0 : x > 0) && x <= 9999999999999999 && Math.abs(x * 100 - Math.round(x * 100)) < 1e-7;
    if (!f.nombre.trim()) this.formError = 'El nombre es obligatorio.';
    else if (f.nombre.trim().length > 200 || (f.descripcion?.length ?? 0) > 1000) this.formError = 'Revisa la longitud del nombre o la descripción.';
    else if (!f.fechaInicio || !f.fechaFin || f.fechaFin < f.fechaInicio) this.formError = 'Indica una vigencia válida.';
    else if (!Number.isInteger(f.prioridad) || f.prioridad <= 0 || f.prioridad > 2147483647) this.formError = 'La prioridad debe ser un entero mayor que cero.';
    else if (!f.productoIds.length && !f.categoriaIds.length) this.formError = 'Selecciona al menos un producto o categoría.';
    else if (f.diasSemana.some(day => !Number.isInteger(day) || day < 1 || day > 7) || new Set(f.diasSemana).size !== f.diasSemana.length) this.formError = 'Selecciona días válidos sin duplicados.';
    else if (f.tipoPromocion === 'Porcentaje' && (f.porcentajeDescuento === null || !Number.isFinite(f.porcentajeDescuento) || f.porcentajeDescuento <= 0 || f.porcentajeDescuento > 100 || Math.abs(f.porcentajeDescuento * 10000 - Math.round(f.porcentajeDescuento * 10000)) > 1e-7)) this.formError = 'El porcentaje debe ser mayor que 0 y no mayor que 100, con hasta cuatro decimales.';
    else if (f.tipoPromocion === 'MontoFijo' && !money(f.montoDescuento, false)) this.formError = 'Indica un monto de descuento mayor que cero, con hasta dos decimales.';
    else if ((f.tipoPromocion === 'PrecioFijo' || f.tipoPromocion === 'NxM' && f.reglaBeneficio === 'PrecioFijo') && !money(f.precioFijo, true)) this.formError = 'Indica un precio fijo válido, con hasta dos decimales.';
    else if (f.tipoPromocion === 'NxM' && (!Number.isInteger(f.cantidadLleva) || !Number.isInteger(f.cantidadPaga) || !f.cantidadPaga || f.cantidadPaga <= 0 || !f.cantidadLleva || f.cantidadLleva <= f.cantidadPaga || f.cantidadLleva > 2147483647)) this.formError = 'Indica cantidades enteras: lleva debe ser mayor que paga y paga mayor que cero.';
    else if (f.tipoPromocion === 'NxM' && (!['MenorPrecio', 'MismoPrecio', 'PrecioFijo'].includes(f.reglaBeneficio ?? '') || !['ProductosElegibles', 'MismoProducto'].includes(f.agrupacionNxM ?? ''))) this.formError = 'Selecciona la regla de beneficio y la agrupación.';
    else { this.formError = ''; this.saving = true; const request = { ...f, nombre: f.nombre.trim(), descripcion: f.descripcion?.trim() || null }; this.api.save(request, this.editing?.promocionId).pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: () => { this.showForm = false; this.feedback = 'Promoción guardada correctamente.'; this.load(); }, error: (e: HttpErrorResponse) => { const errors = e.error?.errors; this.formError = errors ? (Object.values(errors).flat() as string[]).join(' ') : 'No fue posible guardar la promoción.'; } }); }
  }
  setStatus(p: Promotion) { this.saving = true; this.api.status(p.promocionId, !p.activa).pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: () => { this.confirmItem = null; this.feedback = p.activa ? 'Promoción desactivada.' : 'Promoción activada.'; this.load(); }, error: () => { this.confirmItem = null; this.error = 'No fue posible cambiar el estado.'; } }); }
}
