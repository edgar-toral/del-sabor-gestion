import { Routes } from '@angular/router';
import { SalesHomeComponent } from './sales/pages/sales-home/sales-home';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'ventas' },
  { path: 'ventas', component: SalesHomeComponent }
];
