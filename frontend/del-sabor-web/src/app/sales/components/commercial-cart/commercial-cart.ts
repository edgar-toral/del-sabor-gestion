import { ChangeDetectorRef, Component, EventEmitter, Input, OnDestroy, OnInit, Output, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Subject, Subscription, catchError, of, switchMap, timer } from 'rxjs';
import { CartItemInput, CartOptions, CartRequest, CartResult } from '../../models/commercial-cart';
import { CommercialCartService } from '../../services/commercial-cart.service';

@Component({ selector: 'app-commercial-cart', imports: [FormsModule], templateUrl: './commercial-cart.html', styleUrl: './commercial-cart.scss' })
export class CommercialCartComponent implements OnInit, OnDestroy {
  @Input() initialCart: CartRequest | null = null;
  @Input() initialResult: CartResult | null = null;
  @Input() embedded = false;
  @Input() additionalCharges = 0;
  @Input() allowedChannelIds: number[] | null = null;
  @Output() readonly cartChange = new EventEmitter<CartResult | null>();
  private readonly api = inject(CommercialCartService); private readonly cd = inject(ChangeDetectorRef);
  private readonly changes = new Subject<CartRequest>(); private subscriptions = new Subscription();
  options: CartOptions = { productos: [], clientes: [], canales: [] };
  cart: CartRequest = { clienteId: null, canalVentaId: null, fecha: null, items: [] };
  result: CartResult | null = null; historical = false; loading = true; optionsReady = false; calculating = false; error = ''; optionsError = ''; search = ''; selectedCategory: number | null = null; selectedProduct: number | null = null;
  private today() { return new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Mexico_City', year: 'numeric', month: '2-digit', day: '2-digit' }).format(new Date()); }
  ngOnInit() {
    this.cart = this.initialCart ? { ...this.initialCart, items: this.initialCart.items.map(item => ({ ...item })) } : this.cart;
    this.cart.fecha ||= this.today();
    this.result = this.initialResult; this.historical = !!this.initialResult;
    this.subscriptions.add(this.changes.pipe(switchMap(request => timer(300).pipe(switchMap(() => this.api.calculate(request)), catchError(() => { this.error = 'No fue posible calcular el carrito. Revisa la conexión y vuelve a intentarlo.'; return of(null); })))).subscribe(result => { this.result = result; this.calculating = false; this.cartChange.emit(result); this.cd.markForCheck(); }));
    this.loadOptions();
  }
  loadOptions() { this.loading = true; this.optionsReady = false; this.optionsError = ''; this.subscriptions.add(this.api.options().subscribe({ next: options => { this.options = options; this.loading = false; this.optionsReady = true; if (!this.historical) this.changed(); this.cd.markForCheck(); }, error: (e: HttpErrorResponse) => { this.optionsError = e.status === 404 ? 'La API en ejecución no incluye el carrito comercial. Reinicia el backend actualizado y vuelve a intentarlo.' : 'No fue posible cargar los productos, clientes y canales. Comprueba la conexión con la API.'; this.loading = false; this.cd.markForCheck(); } })); }
  ngOnDestroy() { this.subscriptions.unsubscribe(); this.changes.complete(); }
  changed() { this.historical = false; this.result = null; this.cartChange.emit(null); this.error = ''; this.calculating = true; this.changes.next({ ...this.cart, fecha: this.cart.fecha || null, items: this.cart.items.map(item => ({ ...item, cantidad: item.cantidad ?? 0, descuentoManual: item.descuentoManual ?? -1 })) }); }
  categories() { return [...new Map(this.options.productos.map(p => [p.categoriaId, { id: p.categoriaId, nombre: p.categoria }])).values()].sort((a, b) => a.nombre.localeCompare(b.nombre, 'es')); }
  availableChannels() { return this.allowedChannelIds === null ? this.options.canales : this.options.canales.filter(c => this.allowedChannelIds!.includes(c.id)); }
  filteredProducts() { const term = this.search.trim().toLocaleLowerCase('es'); return this.options.productos.filter(p => (!this.selectedCategory || p.categoriaId === this.selectedCategory) && p.nombre.toLocaleLowerCase('es').includes(term)); }
  filterChanged() { this.selectedProduct = null; }
  add() { if (!this.selectedProduct) return; this.cart.items.push({ productoId: this.selectedProduct, cantidad: 1, esPrecioManual: false, precioUnitario: null, motivoPrecio: '', descuentoManual: 0, motivoDescuento: '', personalizacion: '', notas: '' }); this.selectedProduct = null; this.changed(); }
  remove(index: number) { this.cart.items.splice(index, 1); this.changed(); }
  manual(item: CartItemInput, index: number) { item.esPrecioManual = true; item.precioUnitario = this.result?.items[index]?.precioUnitario ?? null; this.changed(); }
  reset(item: CartItemInput) { item.esPrecioManual = false; item.precioUnitario = null; item.motivoPrecio = ''; this.changed(); }
  name(id: number) { return this.options.productos.find(x => x.id === id)?.nombre ?? this.initialResult?.items.find(x => x.productoId === id)?.producto ?? 'Producto inactivo'; }
  money(value: number | null | undefined) { return value == null ? '—' : `$${value.toFixed(2)}`; }
}
