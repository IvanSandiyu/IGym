import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { AdminLayout } from './layout/admin-layout';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/login/login').then((m) => m.Login),
  },
  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [authGuard],
    children: [
      { path: '', loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard) },
      { path: 'socios', loadComponent: () => import('./features/socios/socios').then((m) => m.Socios) },
      { path: 'planes', loadComponent: () => import('./features/planes/planes').then((m) => m.Planes) },
      {
        path: 'membresias',
        loadComponent: () => import('./features/membresias/membresias').then((m) => m.Membresias),
      },
      { path: 'pagos', loadComponent: () => import('./features/pagos/pagos').then((m) => m.Pagos) },
      { path: 'checkins', loadComponent: () => import('./features/checkins/checkins').then((m) => m.Checkins) },
      { path: 'reportes', loadComponent: () => import('./features/reportes/reportes').then((m) => m.Reportes) },
    ],
  },
  {
    path: 'ingreso',
    canActivate: [authGuard],
    loadComponent: () => import('./features/ingreso/ingreso').then((m) => m.Ingreso),
  },
  { path: '', redirectTo: 'admin', pathMatch: 'full' },
  { path: '**', redirectTo: 'admin' },
];
