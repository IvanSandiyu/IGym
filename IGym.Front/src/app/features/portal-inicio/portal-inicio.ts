import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SocioPortal } from '../../core/models/api.models';
import { PortalService } from '../../core/services/portal.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-portal-inicio',
  imports: [RouterLink],
  templateUrl: './portal-inicio.html',
  styleUrl: './portal-inicio.css',
})
export class PortalInicio implements OnInit {
  private readonly service = inject(PortalService);

  readonly perfil = signal<SocioPortal | null>(null);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly formatoFecha = fechaCorta;
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service.perfil().subscribe({
      next: (perfil) => {
        this.perfil.set(perfil);
        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo cargar tu información.'));
        this.cargando.set(false);
      },
    });
  }

  badgeMembresia(estado: string): string {
    switch (estado) {
      case 'Activa':
        return 'badge-success';
      case 'Vencida':
        return 'badge-danger';
      case 'Programada':
        return 'badge-warning';
      default:
        return 'badge-neutral';
    }
  }
}
