import { Routes } from '@angular/router';
import { CatalogPageComponent } from './catalog-page/catalog-page';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'catalogos/unidades-medida' },
  { path: 'catalogos/unidades-medida', component: CatalogPageComponent, data: { kind: 'units' } },
  { path: 'catalogos/categorias-insumo', component: CatalogPageComponent, data: { kind: 'categories' } },
  { path: 'erp/proveedores', component: CatalogPageComponent, data: { kind: 'suppliers' } },
  { path: 'erp/insumos', component: CatalogPageComponent, data: { kind: 'supplies' } },
  { path: 'erp/proveedor-insumos', component: CatalogPageComponent, data: { kind: 'supplierSupplies' } },
  { path: '**', redirectTo: 'catalogos/unidades-medida' }
];
