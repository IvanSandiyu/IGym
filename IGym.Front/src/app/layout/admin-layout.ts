import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';
import { IngresosRealtimeService } from '../core/services/ingresos-realtime.service';
import { KioscoWindowService } from '../core/services/kiosco-window.service';

interface ItemNavegacion {
  ruta: string;
  etiqueta: string;
  icono: string;
  exacto: boolean;
  ventanaNueva?: boolean;
}

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.css',
})
export class AdminLayout implements OnInit, OnDestroy {
  readonly auth = inject(AuthService);
  private readonly kiosco = inject(KioscoWindowService);
  private readonly realtime = inject(IngresosRealtimeService);

  readonly menuAbierto = signal(false);

  readonly navegacion: ItemNavegacion[] = [
    { ruta: '/admin', etiqueta: 'Panel', icono: '▦', exacto: true },
    { ruta: '/admin/socios', etiqueta: 'Socios', icono: '◉', exacto: false },
    { ruta: '/admin/membresias', etiqueta: 'Membresías', icono: '▤', exacto: false },
    { ruta: '/admin/pagos', etiqueta: 'Pagos', icono: '₿', exacto: false },
    { ruta: '/admin/checkins', etiqueta: 'Ingresos', icono: '⇄', exacto: false },
    { ruta: '/admin/rutinas', etiqueta: 'Rutinas', icono: '☰', exacto: false },
    { ruta: '/admin/planes', etiqueta: 'Planes', icono: '◆', exacto: false },
    { ruta: '/admin/reportes', etiqueta: 'Reportes', icono: '◫', exacto: false },
    {
      ruta: '/ingreso',
      etiqueta: 'Pantalla de ingreso',
      icono: '⌨',
      exacto: true,
      ventanaNueva: true,
    },
  ];

  ngOnInit(): void {
    this.realtime.conectar();
  }

  ngOnDestroy(): void {
    this.realtime.desconectar();
  }

  abrirKiosco(): void {
    this.menuAbierto.set(false);

    if (!this.kiosco.abrir()) {
      window.alert(
        'El navegador bloqueó la ventana del kiosco. Permití las ventanas emergentes para este sitio e intentá de nuevo.',
      );
    }
  }

  cerrarSesion(): void {
    this.menuAbierto.set(false);
    this.kiosco.cerrar();
    this.auth.logout();
  }
}
