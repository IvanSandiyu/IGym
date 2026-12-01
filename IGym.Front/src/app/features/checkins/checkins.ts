import { FormsModule } from '@angular/forms';
import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Ingreso, IngresoEvento, ResultadoIngreso } from '../../core/models/api.models';
import { CheckinsService } from '../../core/services/checkins.service';
import { IngresosRealtimeService } from '../../core/services/ingresos-realtime.service';
import { KioscoWindowService } from '../../core/services/kiosco-window.service';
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
  private readonly realtime = inject(IngresosRealtimeService);
  private readonly kiosco = inject(KioscoWindowService);
  private readonly destroyRef = inject(DestroyRef);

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
  readonly estadoConexion = this.realtime.estado;
  readonly ultimoEvento = signal<IngresoEvento | null>(null);
  readonly formatoFecha = fechaCorta;
  readonly formatoFechaHora = fechaHora;

  private temporizadorEvento: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    this.destroyRef.onDestroy(() => this.limpiarTemporizadorEvento());
  }

  ngOnInit(): void {
    this.cargar();

    this.realtime.ingreso$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((evento) => {
        this.ultimoEvento.set(evento);
        this.programarCierreEvento();
        this.cargar(true);
      });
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
        this.cargar(true);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo registrar el ingreso.'));
        this.enviando.set(false);
      },
    });
  }

  abrirKiosco(): void {
    if (!this.kiosco.abrir()) {
      window.alert(
        'El navegador bloqueó la ventana del kiosco. Permití las ventanas emergentes para este sitio e intentá de nuevo.',
      );
    }
  }

  cerrarEvento(): void {
    this.limpiarTemporizadorEvento();
    this.ultimoEvento.set(null);
  }

  cargar(silencioso = false): void {
    if (!silencioso) {
      this.cargando.set(true);
    }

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

  private programarCierreEvento(): void {
    this.limpiarTemporizadorEvento();
    this.temporizadorEvento = setTimeout(() => {
      this.ultimoEvento.set(null);
      this.temporizadorEvento = null;
    }, 6000);
  }

  private limpiarTemporizadorEvento(): void {
    if (this.temporizadorEvento !== null) {
      clearTimeout(this.temporizadorEvento);
      this.temporizadorEvento = null;
    }
  }
}
