import { FormsModule } from '@angular/forms';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Recaudacion, ResumenGeneral } from '../../core/models/api.models';
import { ReportesService } from '../../core/services/reportes.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, hoyIso, moneda } from '../../core/utils/formato';

@Component({
  selector: 'app-reportes',
  imports: [FormsModule],
  templateUrl: './reportes.html',
  styleUrl: './reportes.css',
})
export class Reportes implements OnInit {
  private readonly service = inject(ReportesService);

  readonly resumen = signal<ResumenGeneral | null>(null);
  readonly recaudacion = signal<Recaudacion | null>(null);
  readonly desde = signal(`${hoyIso().slice(0, 7)}-01`);
  readonly hasta = signal(hoyIso());
  readonly cargando = signal(false);
  readonly error = signal<string | null>(null);
  readonly formatoFecha = fechaCorta;
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
    this.service.resumen().subscribe({
      next: (datos) => this.resumen.set(datos),
      error: (err) => this.error.set(mensajeDeError(err, 'No se pudo cargar el resumen.')),
    });
    this.cargarRecaudacion();
  }

  cargarRecaudacion(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service.recaudacion(this.desde(), this.hasta()).subscribe({
      next: (datos) => {
        this.recaudacion.set(datos);
        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo cargar la recaudación. Revisá el rango de fechas.'));
        this.cargando.set(false);
      },
    });
  }

  diasConPagos() {
    return (this.recaudacion()?.porDia ?? []).filter((dia) => dia.total > 0);
  }

  maxDiario(): number {
    return Math.max(1, ...this.diasConPagos().map((dia) => dia.total));
  }

  porcentaje(total: number): number {
    return Math.round((total / this.maxDiario()) * 100);
  }
}
