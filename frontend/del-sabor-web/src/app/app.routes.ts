import { Routes } from '@angular/router';
import { SalesHomeComponent } from './sales/pages/sales-home/sales-home';
import { SalesChannelsComponent } from './sales/pages/channels/sales-channels';
import { PricingComponent } from './sales/pages/pricing/pricing';
import { PromotionsComponent } from './sales/pages/promotions/promotions';
import { ProductCatalogComponent } from './product-catalog/product-catalog';
import { CommercialCartComponent } from './sales/components/commercial-cart/commercial-cart';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'ventas' },
  { path: 'ventas', component: SalesHomeComponent },
  { path: 'ventas/canales', component: SalesChannelsComponent },
  { path: 'ventas/precios', component: PricingComponent },
  { path: 'ventas/promociones', component: PromotionsComponent },
  { path: 'ventas/carrito', component: CommercialCartComponent },
  { path: 'productos', component: ProductCatalogComponent, data: { kind: 'products' } },
  { path: 'productos/categorias', component: ProductCatalogComponent, data: { kind: 'categories' } }
];
