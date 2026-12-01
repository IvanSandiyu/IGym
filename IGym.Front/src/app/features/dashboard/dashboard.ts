import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { ResumenGeneral } from '../../core/models/api.models';
import { IngresosRealtimeService } from '../../core/services/ingresos-realtime.service';
import { KioscoWindowService } from '../../core/services/kiosco-window.service';
import { ReportesService } from '../../core/services/reportes.service';
import { mensajeDeError } from '../../core/utils/errores';
import { moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  private readonly reportes = inject(ReportesService);
  private readonly realtime = inject(IngresosRealtimeService);
  private readonly kiosco = inject(KioscoWindowService);
  private readonly destroyRef = inject(DestroyRef);

  readonly resumen = signal<ResumenGeneral | null>(null);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly estadoConexion = this.realtime.estado;
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
    this.cargarResumen();

    this.realtime.ingreso$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.cargarResumen(true));
  }

  abrirKiosco(): void {
    if (!this.kiosco.abrir()) {
      window.alert(
        'El navegador bloqueó la ventana del kiosco. Permití las ventanas emergentes para este sitio e intentá de nuevo.',
      );
    }
  }

  textoConexion(): string {
    switch (this.estadoConexion()) {
      case 'conectado':
        return 'En vivo';
      case 'conectando':
        return 'Conectando…';
      case 'reconectando':
        return 'Reconectando…';
      default:
        return 'Sin conexión en vivo';
    }
  }

  private cargarResumen(silencioso = false): void {
    if (!silencioso) {
      this.cargando.set(true);
    }

    this.reportes.resumen().subscribe({
      next: (datos) => {
        this.resumen.set(datos);
        this.error.set(null);
        this.cargando.set(false);
      },
      error: (err) => {
        if (!silencioso) {
          this.error.set(mensajeDeError(err, 'No se pudo cargar el resumen.'));
          this.cargando.set(false);
        }
      },
    });
  }
}
