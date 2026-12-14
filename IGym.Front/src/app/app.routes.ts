import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { ingresoGuard } from './core/guards/ingreso.guard';
import { socioGuard } from './core/guards/socio.guard';
import { AdminLayout } from './layout/admin-layout';
import { PortalLayout } from './layout/portal-layout';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/login/login').then((m) => m.Login),
  },
  {
    path: 'portal/login',
    loadComponent: () =>
      import('./features/portal-login/portal-login').then((m) => m.PortalLogin),
  },
  {
    path: 'portal',
    component: PortalLayout,
    canActivate: [socioGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/portal-inicio/portal-inicio').then((m) => m.PortalInicio),
      },
      {
        path: 'rutinas',
        loadComponent: () => import('./features/rutinas/rutinas').then((m) => m.Rutinas),
      },
      {
        path: 'cambiar-password',
        loadComponent: () =>
          import('./features/portal-cambiar-password/portal-cambiar-password').then(
            (m) => m.PortalCambiarPassword,
          ),
      },
      {
        path: 'mis-rutinas',
        loadComponent: () =>
          import('./features/mis-rutinas/mis-rutinas').then((m) => m.MisRutinas),
      },
      {
        path: 'historial',
        loadComponent: () =>
          import('./features/historial-entrenamiento/historial-entrenamiento').then(
            (m) => m.HistorialEntrenamiento,
          ),
      },
      {
        path: 'escanear',
        loadComponent: () =>
          import('./features/escanear-maquina/escanear-maquina').then((m) => m.EscanearMaquina),
      },
    ],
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
      { path: 'rutinas', loadComponent: () => import('./features/rutinas/rutinas').then((m) => m.Rutinas) },
      { path: 'reportes', loadComponent: () => import('./features/reportes/reportes').then((m) => m.Reportes) },
    ],
  },
  {
    path: 'ingreso',
    canActivate: [ingresoGuard],
    loadComponent: () => import('./features/ingreso/ingreso').then((m) => m.Ingreso),
  },
  { path: '', redirectTo: 'admin', pathMatch: 'full' },
  { path: '**', redirectTo: 'admin' },
];
