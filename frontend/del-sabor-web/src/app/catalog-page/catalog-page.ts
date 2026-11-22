import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CatalogApiService, CatalogKind } from './catalog-api.service';

const meta: Record<CatalogKind, { title: string; subtitle: string; singular: string }> = {
  units: { title: 'Unidades de medida', subtitle: 'Define las unidades base para insumos y presentaciones.', singular: 'unidad' },
  categories: { title: 'Categorías de insumo', subtitle: 'Clasifica ingredientes, presentaciones y consumibles.', singular: 'categoría' },
  suppliers: { title: 'Proveedores', subtitle: 'Administra distribuidores, tiendas y proveedores de empaques.', singular: 'proveedor' },
  supplies: { title: 'Insumos', subtitle: 'Catálogo base para compras, inventario, recetas y producción.', singular: 'insumo' },
  supplierSupplies: { title: 'Proveedor · insumos', subtitle: 'Registra presentaciones y precios de referencia por proveedor.', singular: 'relación' }
};

@Component({ selector: 'app-catalog-page', imports: [CommonModule, FormsModule], templateUrl: './catalog-page.html', styleUrl: './catalog-page.scss' })
export class CatalogPageComponent implements OnInit {
  kind!: CatalogKind; meta!: typeof meta[CatalogKind]; rows: any[] = []; search = ''; active = true; busy = false; error = '';
  editing: any | null = null; showForm = false; form: any = {}; categories: any[] = []; units: any[] = []; suppliers: any[] = []; supplies: any[] = [];
  constructor(private route: ActivatedRoute, private api: CatalogApiService) {}
  ngOnInit() { this.kind = this.route.snapshot.data['kind']; this.meta = meta[this.kind]; this.loadLookups(); this.load(); }
  load() { this.busy = true; this.error = ''; const query: any = this.kind === 'supplierSupplies' ? {} : { search: this.search, active: this.active }; this.api.list(this.kind, query).subscribe({ next: r => { this.rows = r; this.busy = false; }, error: e => this.fail(e) }); }
  loadLookups() { if (this.kind === 'supplies' || this.kind === 'supplierSupplies') { this.api.list('units', { active: true }).subscribe(x => this.units = x); } if (this.kind === 'supplies') this.api.list('categories', { active: true }).subscribe(x => this.categories = x); if (this.kind === 'supplierSupplies') { this.api.list('suppliers', { active: true }).subscribe(x => this.suppliers = x); this.api.list('supplies', { active: true }).subscribe(x => this.supplies = x); } }
  open(row?: any) { this.editing = row ?? null; this.form = row ? { ...row } : this.defaults(); this.showForm = true; this.error = ''; }
  close() { this.editing = null; this.showForm = false; this.form = {}; }
  defaults() { if (this.kind === 'units') return { nombre: '', abreviatura: '' }; if (this.kind === 'categories') return { nombre: '', descripcion: '' }; if (this.kind === 'suppliers') return { nombre: '', rfc: '', nombreContacto: '', telefono: '', email: '', direccion: '', notas: '' }; if (this.kind === 'supplies') return { nombre: '', descripcion: '', categoriaInsumoId: '', unidadBaseId: '', controlaCaducidad: false, stockMinimo: 0 }; return { proveedorId: '', insumoId: '', unidadMedidaId: '', nombrePresentacion: '', contenidoCantidad: '', precioReferencia: '' }; }
  id(row: any) { return row[`${this.key()}Id`]; }
  key() { return this.kind === 'units' ? 'unidadMedida' : this.kind === 'categories' ? 'categoriaInsumo' : this.kind === 'suppliers' ? 'proveedor' : this.kind === 'supplies' ? 'insumo' : 'proveedorInsumo'; }
  save() { const id = this.editing ? this.id(this.editing) : undefined; this.busy = true; this.api.save(this.kind, this.payload(), id).subscribe({ next: () => { this.close(); this.load(); }, error: e => this.fail(e) }); }
  payload() { const p = { ...this.form }; if (this.kind === 'supplies') { p.categoriaInsumoId = +p.categoriaInsumoId; p.unidadBaseId = +p.unidadBaseId; p.stockMinimo = p.stockMinimo === '' ? null : +p.stockMinimo; } if (this.kind === 'supplierSupplies') { p.proveedorId = +p.proveedorId; p.insumoId = +p.insumoId; p.unidadMedidaId = +p.unidadMedidaId; p.contenidoCantidad = +p.contenidoCantidad; p.precioReferencia = p.precioReferencia === '' ? null : +p.precioReferencia; } return p; }
  toggle(row: any) { this.api.toggle(this.kind, this.id(row)).subscribe({ next: () => this.load(), error: e => this.fail(e) }); }
  isActive(row: any) { return row.activa ?? row.activo; }
  fail(e: any) { this.busy = false; this.error = e?.error?.detail || e?.error?.title || 'No fue posible completar la operación.'; }
}
