import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.css',
})
export class AdminLayout {
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);
  readonly menuAbierto = signal(false);

  readonly navegacion = [
    { ruta: '/admin', etiqueta: 'Panel', icono: '▦', exacto: true },
    { ruta: '/admin/socios', etiqueta: 'Socios', icono: '◉', exacto: false },
    { ruta: '/admin/membresias', etiqueta: 'Membresías', icono: '▤', exacto: false },
    { ruta: '/admin/pagos', etiqueta: 'Pagos', icono: '₿', exacto: false },
    { ruta: '/admin/checkins', etiqueta: 'Ingresos', icono: '⇄', exacto: false },
    { ruta: '/admin/planes', etiqueta: 'Planes', icono: '◆', exacto: false },
    { ruta: '/admin/reportes', etiqueta: 'Reportes', icono: '◫', exacto: false },
    { ruta: '/ingreso', etiqueta: 'Pantalla de ingreso', icono: '⌨', exacto: true },
  ];

  cerrarSesion(): void {
    this.menuAbierto.set(false);
    this.auth.logout();
    void this.router.navigate(['/login']);
  }
}
