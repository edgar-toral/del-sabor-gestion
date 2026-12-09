import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize, forkJoin, Observable, of } from 'rxjs';
import { Product, ProductCategory, ProductCatalogService, ProductRequest } from './product-catalog.service';

@Component({ selector: 'app-product-catalog', imports: [FormsModule, RouterLink], templateUrl: './product-catalog.html', styleUrl: './product-catalog.scss' })
export class ProductCatalogComponent implements OnInit {
  private readonly api = inject(ProductCatalogService); private readonly cd = inject(ChangeDetectorRef); private readonly route = inject(ActivatedRoute);
  readonly types = ['Estandar', 'Personalizado', 'Postre', 'Cupcake', 'Complemento', 'Otro'];
  kind: 'categories' | 'products' = 'products'; categories: ProductCategory[] = []; products: Product[] = [];
  search = ''; categoryFilter = ''; activeFilter = ''; loading = false; saving = false; showForm = false; error = ''; formError = ''; feedback = '';
  editing: ProductCategory | Product | null = null; confirmItem: ProductCategory | Product | null = null;
  form: ProductRequest = this.empty();
  private empty(): ProductRequest { return { nombre: '', descripcion: '', categoriaProductoId: null, tipoProducto: 'Estandar', esPersonalizable: false }; }
  ngOnInit() { this.route.data.subscribe(data => { this.kind = data['kind']; this.search = ''; this.categoryFilter = ''; this.activeFilter = ''; this.feedback = ''; this.showForm = false; this.load(); }); }
  load() {
    this.loading = true; this.error = '';
    const request = forkJoin({ categories: this.api.categories(this.kind === 'categories' ? this.search : ''), products: this.kind === 'products' ? this.api.products(this.search, this.categoryFilter, this.activeFilter) : of([] as Product[]) });
    request.pipe(finalize(() => { this.loading = false; this.cd.markForCheck(); })).subscribe({ next: result => { this.categories = result.categories; this.products = result.products; }, error: () => this.error = 'No fue posible cargar el catálogo. Revisa la conexión e inténtalo nuevamente.' });
  }
  open(item?: ProductCategory | Product) {
    this.editing = item ?? null; this.formError = ''; this.feedback = ''; this.showForm = true; this.form = this.empty();
    if (item) { this.form.nombre = item.nombre; this.form.descripcion = item.descripcion; if ('productoId' in item) { this.form.categoriaProductoId = item.categoriaProductoId; this.form.tipoProducto = item.tipoProducto ?? ''; this.form.esPersonalizable = item.esPersonalizable; } }
  }
  save() {
    const name = this.form.nombre.trim();
    if (!name) { this.formError = 'El nombre es obligatorio.'; return; }
    if (name.length > (this.kind === 'categories' ? 100 : 200)) { this.formError = 'El nombre excede la longitud permitida.'; return; }
    if ((this.form.descripcion?.length ?? 0) > (this.kind === 'categories' ? 500 : 1000)) { this.formError = 'La descripción excede la longitud permitida.'; return; }
    if (this.kind === 'products' && !this.form.categoriaProductoId) { this.formError = 'Selecciona una categoría activa.'; return; }
    if (this.kind === 'products' && !this.types.includes(this.form.tipoProducto)) { this.formError = 'Selecciona un tipo de producto válido.'; return; }
    this.saving = true; this.formError = ''; const data = { ...this.form, nombre: name, descripcion: this.form.descripcion?.trim() || null };
    const request: Observable<unknown> = this.kind === 'categories' ? this.api.saveCategory(data, this.editing && 'categoriaProductoId' in this.editing && !('productoId' in this.editing) ? this.editing.categoriaProductoId : undefined) : this.api.saveProduct(data, this.editing && 'productoId' in this.editing ? this.editing.productoId : undefined);
    request.pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: () => { this.showForm = false; this.feedback = 'Guardado correctamente.'; this.load(); }, error: (e: HttpErrorResponse) => { const errors = e.error?.errors; this.formError = e.status === 409 ? 'Ya existe una categoría con ese nombre.' : errors ? (Object.values(errors).flat() as string[]).join(' ') : 'No fue posible guardar. Inténtalo nuevamente.'; } });
  }
  isActive(item: ProductCategory | Product): boolean { return 'productoId' in item ? item.activo : item.activa; }
  changeStatus(item: ProductCategory | Product) { if (this.isActive(item)) this.confirmItem = item; else this.setStatus(item); }
  setStatus(item: ProductCategory | Product) {
    const id = 'productoId' in item ? item.productoId : item.categoriaProductoId; const active = !this.isActive(item);
    this.saving = true; this.error = ''; this.api.status(this.kind, id, active).pipe(finalize(() => { this.saving = false; this.cd.markForCheck(); })).subscribe({ next: () => { this.confirmItem = null; this.feedback = active ? 'Activado correctamente.' : 'Desactivado correctamente.'; this.load(); }, error: () => { this.confirmItem = null; this.error = 'No fue posible cambiar el estado.'; } });
  }
}
