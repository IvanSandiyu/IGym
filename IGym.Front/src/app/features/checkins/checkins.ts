import { FormsModule } from '@angular/forms';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Ingreso, ResultadoIngreso } from '../../core/models/api.models';
import { CheckinsService } from '../../core/services/checkins.service';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, fechaHora, hoyIso } from '../../core/utils/formato';

@Component({
  selector: 'app-checkins',
  imports: [FormsModule],
  templateUrl: './checkins.html',
  styleUrl: './checkins.css',
})
export class Checkins implements OnInit {
  private readonly service = inject(CheckinsService);

  readonly documento = signal('');
  readonly resultado = signal<ResultadoIngreso | null>(null);
  readonly enviando = signal(false);
  readonly error = signal<string | null>(null);
  readonly ingresos = signal<Ingreso[]>([]);
  readonly pagina = signal(1);
  readonly total = signal(0);
  readonly totalPaginas = signal(0);
  readonly fecha = signal(hoyIso());
  readonly socioId = signal<number | null>(null);
  readonly filtroAutorizado = signal('');
  readonly cargando = signal(false);
  readonly formatoFecha = fechaCorta;
  readonly formatoFechaHora = fechaHora;

  ngOnInit(): void {
    this.cargar();
  }

  registrar(): void {
    this.error.set(null);
    this.resultado.set(null);

    const documento = this.documento().trim();
    if (!/^\d{7,8}$/.test(documento)) {
      this.error.set('Ingresá un DNI válido de 7 u 8 dígitos.');
      return;
    }

    this.enviando.set(true);
    this.service.registrar(documento).subscribe({
      next: (respuesta) => {
        this.resultado.set(respuesta);
        this.enviando.set(false);
        this.documento.set('');
        this.cargar();
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo registrar el ingreso.'));
        this.enviando.set(false);
      },
    });
  }

  cargar(): void {
    this.cargando.set(true);
    const filtro = this.filtroAutorizado();
    this.service
      .listar({
        fecha: this.fecha() || undefined,
        socioId: this.socioId() ?? undefined,
        soloAutorizados: filtro === '' ? null : filtro === 'true',
        pagina: this.pagina(),
        tamanoPagina: 10,
      })
      .subscribe({
        next: (respuesta) => {
          this.ingresos.set(respuesta.items);
          this.total.set(respuesta.total);
          this.totalPaginas.set(respuesta.totalPaginas);
          this.cargando.set(false);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo cargar el historial de ingresos.'));
          this.cargando.set(false);
        },
      });
  }

  aplicarFiltros(): void {
    this.pagina.set(1);
    this.cargar();
  }

  cambiarPagina(nueva: number): void {
    if (nueva < 1 || nueva > Math.max(1, this.totalPaginas())) {
      return;
    }
    this.pagina.set(nueva);
    this.cargar();
  }

  haySiguiente(): boolean {
    return this.pagina() < Math.max(1, this.totalPaginas());
  }

  max(a: number, b: number): number {
    return Math.max(a, b);
  }

  motivoLegible(motivo: string | null): string {
    const nombres: Record<string, string> = {
      SocioNoEncontrado: 'Socio no encontrado',
      SocioInactivo: 'Socio inactivo',
      SinMembresia: 'Sin membresía',
      MembresiaVencida: 'Membresía vencida',
      IngresoReciente: 'Ingreso dentro de las últimas 12 h',
    };
    return motivo ? (nombres[motivo] ?? motivo) : '—';
  }
}
