import { Routes } from '@angular/router';
import { authGuard } from './guard/AuthGuard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () =>
      import('./component/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'purchase-bill',
    loadComponent: () =>
      import('./component/purchase-bill/purchase-bill.component').then(m => m.PurchaseBillComponent),
    canActivate: [authGuard]
  },
  { path: '**', redirectTo: 'login' }
];