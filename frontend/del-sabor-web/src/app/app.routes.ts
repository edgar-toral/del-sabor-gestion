import { Routes } from '@angular/router';
import { SalesHomeComponent } from './sales/pages/sales-home/sales-home';
import { SalesChannelsComponent } from './sales/pages/channels/sales-channels';
import { ProductCatalogComponent } from './product-catalog/product-catalog';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'ventas' },
  { path: 'ventas', component: SalesHomeComponent },
  { path: 'ventas/canales', component: SalesChannelsComponent },
  { path: 'productos', component: ProductCatalogComponent, data: { kind: 'products' } },
  { path: 'productos/categorias', component: ProductCatalogComponent, data: { kind: 'categories' } }
];
