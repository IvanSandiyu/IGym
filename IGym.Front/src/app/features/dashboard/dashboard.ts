import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ResumenGeneral } from '../../core/models/api.models';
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

  readonly resumen = signal<ResumenGeneral | null>(null);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly formatoMoneda = moneda;

  ngOnInit(): void {
    this.reportes.resumen().subscribe({
      next: (datos) => {
        this.resumen.set(datos);
        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo cargar el resumen.'));
        this.cargando.set(false);
      },
    });
  }
}
