import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { timeout } from 'rxjs';

type PageKey = 'purchases' | 'inventory' | 'paymentMethods' | 'partnerAccounts';
type PageConfig = { title: string; description: string; singular: string; endpoint: string; empty: string; activeFilter: boolean; editable: boolean; toggleable: boolean; notice?: string };

const config: Record<PageKey, PageConfig> = {
  purchases: { title: 'Compras', description: 'Registra compras antes de afectar el inventario.', singular: 'compra', endpoint: '/api/erp/compras', empty: 'No hay compras para mostrar.', activeFilter: false, editable: false, toggleable: false, notice: 'La API actual no expone edición ni desactivación de compras.' },
  inventory: { title: 'Inventario', description: 'Existencias calculadas desde lotes activos.', singular: 'ajuste', endpoint: '/api/erp/inventario', empty: 'No hay existencias para mostrar.', activeFilter: false, editable: false, toggleable: false, notice: 'Los ajustes se registran como movimientos; la API no permite editarlos ni desactivarlos.' },
  paymentMethods: { title: 'Medios de pago', description: 'Medios del negocio y tarjetas personales de socios.', singular: 'medio de pago', endpoint: '/api/administracion/medios-pago', empty: 'No hay medios de pago para mostrar.', activeFilter: true, editable: true, toggleable: true },
  partnerAccounts: { title: 'Cuentas de socios', description: 'Saldos a favor calculados desde movimientos.', singular: 'cuenta de socio', endpoint: '/api/administracion/cuentas-socios', empty: 'No hay cuentas de socios para mostrar.', activeFilter: true, editable: false, toggleable: false, notice: 'La API actual no expone edición ni activar/desactivar cuentas de socios.' }
};

@Component({ selector: 'app-purchasing-page', imports: [CommonModule, FormsModule], templateUrl: './purchasing-page.html', styleUrls: ['../catalog-page/catalog-page.scss', './purchasing-page.scss'] })
export class PurchasingPageComponent implements OnInit {
  page!: PageKey; meta!: PageConfig; rows: any[] = []; allRows: any[] = []; search = ''; active = true; loading = true; saving = false; error = '';
  showForm = false; editing: any | null = null; form: any = {}; formError = ''; showRelated = false; relatedType: 'provider' | 'supply' = 'provider'; related: any = {}; relatedError = ''; relatedSaving = false;
  providers: any[] = []; supplies: any[] = []; channels: any[] = []; users: any[] = []; categories: any[] = []; units: any[] = []; lots: any[] = [];

  constructor(private route: ActivatedRoute, private http: HttpClient) {}

  ngOnInit() { this.page = this.route.snapshot.data['page']; this.meta = config[this.page]; this.active = true; this.loadLookups(); this.load(); }
  request(url: string) { return this.http.get<any[]>(url).pipe(timeout(8000)); }
  loadLookups() {
    this.request('/api/erp/proveedores?active=true').subscribe(x => this.providers = x);
    this.request('/api/erp/insumos?active=true').subscribe(x => this.supplies = x);
    this.request('/api/erp/canales-compra').subscribe(x => this.channels = x.filter(c => c.activo));
    this.request('/api/administracion/usuarios').subscribe(x => this.users = x);
    this.request('/api/catalogos/categorias-insumo?active=true').subscribe(x => this.categories = x);
    this.request('/api/catalogos/unidades-medida?active=true').subscribe(x => this.units = x);
    this.request('/api/erp/inventario/lotes').subscribe(x => this.lots = x.filter(l => l.activo));
  }
  load() {
    this.loading = true; this.error = '';
    this.request(this.meta.endpoint).subscribe({ next: rows => { this.allRows = rows; this.applyFilters(); this.loading = false; }, error: error => this.fail(error) });
  }
  applyFilters() {
    const query = this.search.trim().toLowerCase();
    this.rows = this.allRows.filter(row => {
      const matchesSearch = !query || JSON.stringify(row).toLowerCase().includes(query);
      return matchesSearch && (!this.meta.activeFilter || this.isActive(row) === this.active);
    });
  }
  open(row?: any) { this.editing = row ?? null; this.form = row ? { ...row } : this.defaults(); this.formError = ''; this.error = ''; this.showForm = true; }
  close() { this.showForm = false; this.editing = null; this.form = {}; this.formError = ''; }
  defaults() {
    if (this.page === 'paymentMethods') return { nombre: '', tipo: 'Efectivo', esDelNegocio: true, institucion: '', ultimos4: '', descripcion: '', usuarioPropietarioId: '' };
    if (this.page === 'partnerAccounts') return { usuarioId: '', nombre: '' };
    if (this.page === 'purchases') return { proveedorId: '', canalCompraId: '', tipoCompra: 'Inventario', fechaCompra: new Date().toISOString().slice(0, 16), envio: 0, descuento: 0, insumoId: '', cantidad: 1, precioUnitario: 0 };
    return { loteInventarioId: '', tipoMovimiento: 'Merma', cantidad: 1, observaciones: '' };
  }
  save() {
    this.saving = true;
    const body = this.payload();
    const id = this.editing ? this.id(this.editing) : null;
    const target = this.page === 'inventory' ? '/api/erp/inventario/ajustes' : this.meta.endpoint;
    const request = id && this.page === 'paymentMethods' ? this.http.put(`${target}/${id}`, body) : this.http.post(target, body);
    request.pipe(timeout(10000)).subscribe({ next: () => { this.saving = false; this.close(); this.load(); }, error: error => { this.saving = false; this.formError = this.errorMessage(error); } });
  }
  payload() {
    if (this.page === 'paymentMethods') return { nombre: this.form.nombre, tipo: this.form.tipo, esDelNegocio: this.form.esDelNegocio, usuarioPropietarioId: this.form.esDelNegocio ? null : +this.form.usuarioPropietarioId || null, institucion: this.form.institucion || null, ultimos4: this.form.ultimos4 || null, descripcion: this.form.descripcion || null };
    if (this.page === 'partnerAccounts') return { usuarioId: +this.form.usuarioId, nombre: this.form.nombre };
    if (this.page === 'purchases') return { proveedorId: +this.form.proveedorId, canalCompraId: +this.form.canalCompraId || null, fechaCompra: new Date(this.form.fechaCompra).toISOString(), tipoCompra: this.form.tipoCompra, envio: +this.form.envio || 0, descuento: +this.form.descuento || 0, detalles: [{ insumoId: this.form.tipoCompra === 'Inventario' ? +this.form.insumoId : null, tipoDetalle: this.form.tipoCompra === 'Inventario' ? 'Insumo' : this.form.tipoCompra, descripcion: null, cantidad: +this.form.cantidad, precioUnitario: +this.form.precioUnitario, descuento: 0 }] };
    return { loteInventarioId: +this.form.loteInventarioId, tipoMovimiento: this.form.tipoMovimiento, cantidad: +this.form.cantidad, observaciones: this.form.observaciones || null };
  }
  toggle(row: any) { this.http.patch(`${this.meta.endpoint}/${this.id(row)}/toggle-active`, {}).subscribe({ next: () => this.load(), error: error => this.fail(error) }); }
  relatedOpen(type: 'provider' | 'supply') { this.relatedType = type; this.related = type === 'provider' ? { nombre: '', nombreContacto: '', telefono: '', email: '' } : { nombre: '', categoriaInsumoId: '', unidadBaseId: '', controlaCaducidad: false, stockMinimo: 0 }; this.relatedError = ''; this.relatedSaving = false; this.showRelated = true; }
  relatedSave() {
    const url = this.relatedType === 'provider' ? '/api/erp/proveedores' : '/api/erp/insumos';
    const body = this.relatedType === 'provider' ? { ...this.related, email: this.related.email?.trim() || null } : this.related;
    this.relatedSaving = true;
    this.http.post<any>(url, body).pipe(timeout(10000)).subscribe({ next: item => { this.relatedSaving = false; this.showRelated = false; if (this.relatedType === 'provider') { this.providers = [...this.providers, item]; this.form.proveedorId = item.proveedorId; } else { this.supplies = [...this.supplies, item]; this.form.insumoId = item.insumoId; } }, error: error => { this.relatedSaving = false; this.relatedError = this.errorMessage(error); } });
  }
  id(row: any) { return row[this.page === 'paymentMethods' ? 'medioPagoId' : this.page === 'partnerAccounts' ? 'cuentaSocioId' : this.page === 'purchases' ? 'compraId' : 'insumoId']; }
  isActive(row: any) { return row.activo ?? row.activa; }
  displayId(value: number | null | undefined) { return value == null ? '—' : String(value).padStart(5, '0'); }
  userName(userId: number) { return this.users.find(user => user.usuarioId === userId)?.nombre || this.displayId(userId); }
  money(value: number | null | undefined) { return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(value || 0); }
  purchaseSubtotal() { return (+this.form.cantidad || 0) * (+this.form.precioUnitario || 0); }
  purchaseTotal() { return Math.max(0, this.purchaseSubtotal() - (+this.form.descuento || 0) + (+this.form.envio || 0)); }
  errorMessage(error: any) { return error?.error?.detail || error?.error?.title || (error?.status === 0 ? 'La API no está disponible. Inicia el backend con npm.cmd run dev.' : 'No fue posible completar la operación.'); }
  fail(error: any) { this.loading = false; this.saving = false; this.error = this.errorMessage(error); }
}
