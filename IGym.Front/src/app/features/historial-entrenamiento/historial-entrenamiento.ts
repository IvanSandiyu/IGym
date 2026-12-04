import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  EjercicioHistorial,
  HistorialCargas,
  RegistroCargaHistorial,
} from '../../core/models/api.models';
import { MisRutinasService } from '../../core/services/mis-rutinas.service';
import { mensajeDeError } from '../../core/utils/errores';

type Periodo = 'dia' | 'mes' | 'anio' | 'todo';

interface RegistroVista extends RegistroCargaHistorial {
  deltaPeso: number | null;
  esRecord: boolean;
}

interface GrupoDia {
  fecha: string;
  etiqueta: string;
  volumen: number;
  registros: RegistroVista[];
}

interface Barra {
  etiqueta: string;
  valor: number;
  detalle: string;
}

interface ProgresoEjercicio {
  ejercicioId: string;
  nombre: string;
  sesiones: number;
  pesoMaximo: number;
  pesoUltimo: number;
  variacion: number;
  volumen: number;
}

const NOMBRES_MES = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];

function fechaIso(fecha = new Date()): string {
  const ajustada = new Date(fecha.getTime() - fecha.getTimezoneOffset() * 60000);
  return ajustada.toISOString().slice(0, 10);
}

@Component({
  selector: 'app-historial-entrenamiento',
  imports: [RouterLink],
  templateUrl: './historial-entrenamiento.html',
  styleUrl: './historial-entrenamiento.css',
})
export class HistorialEntrenamiento implements OnInit {
  private readonly service = inject(MisRutinasService);
  private readonly route = inject(ActivatedRoute);
  private solicitud = 0;

  private readonly formatoDia = new Intl.DateTimeFormat('es-AR', {
    weekday: 'long',
    day: '2-digit',
    month: 'long',
  });
  private readonly formatoMes = new Intl.DateTimeFormat('es-AR', {
    month: 'short',
    year: '2-digit',
  });
  private readonly formatoNumero = new Intl.NumberFormat('es-AR', {
    maximumFractionDigits: 1,
  });

  readonly periodo = signal<Periodo>('mes');
  readonly fechaDia = signal(fechaIso());
  readonly mes = signal(fechaIso().slice(0, 7));
  readonly anio = signal(new Date().getFullYear());
  readonly ejercicioId = signal('');
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);
  readonly historial = signal<HistorialCargas | null>(null);

  readonly anios = computed(() => {
    const actual = new Date().getFullYear();
    return Array.from({ length: 11 }, (_, indice) => actual - indice);
  });

  readonly resumen = computed(() => this.historial()?.resumen ?? null);

  readonly ejercicios = computed<EjercicioHistorial[]>(() => this.historial()?.ejercicios ?? []);

  readonly etiquetaAgrupacion = computed(() => {
    switch (this.periodo()) {
      case 'dia':
        return 'ejercicio';
      case 'mes':
        return 'día';
      case 'anio':
        return 'mes';
      default:
        return 'mes';
    }
  });

  readonly etiquetaPeriodo = computed(() => {
    switch (this.periodo()) {
      case 'dia':
        return this.formatearDia(this.fechaDia());
      case 'mes':
        return this.formatearMes(this.mes());
      case 'anio':
        return String(this.anio());
      default:
        return 'Todo el historial';
    }
  });

  readonly registros = computed<RegistroVista[]>(() => {
    const items = this.historial()?.registros ?? [];
    if (items.length === 0) {
      return [];
    }

    const ascendentes = [...items].sort(
      (a, b) => new Date(a.fecha).getTime() - new Date(b.fecha).getTime() || a.id - b.id,
    );

    const ultimoPeso = new Map<string, number>();
    const maximoVisto = new Map<string, number>();
    const deltaPorId = new Map<number, number | null>();
    const recordPorId = new Map<number, boolean>();

    for (const registro of ascendentes) {
      const anterior = ultimoPeso.get(registro.ejercicioId);
      deltaPorId.set(
        registro.id,
        anterior === undefined ? null : Number((registro.peso - anterior).toFixed(2)),
      );
      ultimoPeso.set(registro.ejercicioId, registro.peso);

      const maximo = maximoVisto.get(registro.ejercicioId) ?? 0;
      recordPorId.set(registro.id, maximo > 0 && registro.peso > maximo);
      if (registro.peso > maximo) {
        maximoVisto.set(registro.ejercicioId, registro.peso);
      }
    }

    return items.map((registro) => ({
      ...registro,
      deltaPeso: deltaPorId.get(registro.id) ?? null,
      esRecord: recordPorId.get(registro.id) ?? false,
    }));
  });

  readonly grupos = computed<GrupoDia[]>(() => {
    const mapa = new Map<string, GrupoDia>();

    for (const registro of this.registros()) {
      const clave = registro.fechaLocal.slice(0, 10);
      let grupo = mapa.get(clave);

      if (!grupo) {
        grupo = {
          fecha: clave,
          etiqueta: this.formatearDia(clave),
          volumen: 0,
          registros: [],
        };
        mapa.set(clave, grupo);
      }

      grupo.registros.push(registro);
      grupo.volumen += registro.volumen;
    }

    return [...mapa.values()].sort((a, b) => b.fecha.localeCompare(a.fecha));
  });

  readonly serie = computed<Barra[]>(() => {
    const registros = this.registros();
    if (registros.length === 0) {
      return [];
    }

    switch (this.periodo()) {
      case 'dia': {
        const porEjercicio = new Map<string, { nombre: string; valor: number }>();

        for (const registro of registros) {
          const actual = porEjercicio.get(registro.ejercicioId) ?? {
            nombre: registro.nombre,
            valor: 0,
          };
          actual.valor += registro.volumen;
          porEjercicio.set(registro.ejercicioId, actual);
        }

        return [...porEjercicio.values()]
          .sort((a, b) => b.valor - a.valor)
          .slice(0, 8)
          .map((item) => ({
            etiqueta: this.acortar(item.nombre, 12),
            valor: item.valor,
            detalle: item.nombre,
          }));
      }

      case 'mes': {
        const porDia = new Map<number, number>();

        for (const registro of registros) {
          const dia = Number(registro.fechaLocal.slice(8, 10));
          porDia.set(dia, (porDia.get(dia) ?? 0) + registro.volumen);
        }

        return [...porDia.entries()]
          .sort((a, b) => a[0] - b[0])
          .map(([dia, valor]) => ({
            etiqueta: String(dia),
            valor,
            detalle: `Día ${dia}`,
          }));
      }

      case 'anio': {
        const porMes = new Map<number, number>();

        for (const registro of registros) {
          const mes = Number(registro.fechaLocal.slice(5, 7));
          porMes.set(mes, (porMes.get(mes) ?? 0) + registro.volumen);
        }

        return NOMBRES_MES.map((nombre, indice) => ({
          etiqueta: nombre,
          valor: porMes.get(indice + 1) ?? 0,
          detalle: nombre,
        })).filter((barra) => barra.valor > 0);
      }

      default: {
        const porMes = new Map<string, { etiqueta: string; valor: number }>();

        for (const registro of registros) {
          const clave = registro.fechaLocal.slice(0, 7);
          const actual = porMes.get(clave) ?? {
            etiqueta: this.formatearMes(clave),
            valor: 0,
          };
          actual.valor += registro.volumen;
          porMes.set(clave, actual);
        }

        return [...porMes.entries()]
          .sort((a, b) => a[0].localeCompare(b[0]))
          .slice(-12)
          .map(([, item]) => ({
            etiqueta: item.etiqueta,
            valor: item.valor,
            detalle: item.etiqueta,
          }));
      }
    }
  });

  readonly maxSerie = computed(() => Math.max(1, ...this.serie().map((barra) => barra.valor)));

  readonly progreso = computed<ProgresoEjercicio[]>(() => {
    const mapa = new Map<string, { nombre: string; registros: RegistroVista[] }>();

    for (const registro of this.registros()) {
      const actual = mapa.get(registro.ejercicioId) ?? {
        nombre: registro.nombre,
        registros: [],
      };
      actual.registros.push(registro);
      mapa.set(registro.ejercicioId, actual);
    }

    return [...mapa.entries()]
      .map(([ejercicioId, datos]) => {
        const ascendentes = [...datos.registros].sort(
          (a, b) => new Date(a.fecha).getTime() - new Date(b.fecha).getTime() || a.id - b.id,
        );
        const primero = ascendentes[0];
        const ultimo = ascendentes[ascendentes.length - 1];

        return {
          ejercicioId,
          nombre: datos.nombre,
          sesiones: ascendentes.length,
          pesoMaximo: Math.max(...ascendentes.map((registro) => registro.peso)),
          pesoUltimo: ultimo.peso,
          variacion: Number((ultimo.peso - primero.peso).toFixed(2)),
          volumen: ascendentes.reduce((total, registro) => total + registro.volumen, 0),
        };
      })
      .sort((a, b) => b.volumen - a.volumen);
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const ejercicioId = params.get('ejercicioId') ?? '';
      if (ejercicioId !== this.ejercicioId()) {
        this.ejercicioId.set(ejercicioId);
      }
      this.cargar();
    });
  }

  cambiarPeriodo(periodo: Periodo): void {
    this.periodo.set(periodo);

    if (periodo === 'dia' && !this.fechaDia()) {
      this.fechaDia.set(fechaIso());
    }

    if (periodo === 'mes' && !this.mes()) {
      this.mes.set(fechaIso().slice(0, 7));
    }

    this.cargar();
  }

  cambiarDia(evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    if (!valor) {
      return;
    }

    this.fechaDia.set(valor);
    this.cargar();
  }

  cambiarMes(evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    if (!valor) {
      return;
    }

    this.mes.set(valor);
    this.cargar();
  }

  cambiarAnio(evento: Event): void {
    const valor = Number((evento.target as HTMLSelectElement).value);
    if (Number.isNaN(valor)) {
      return;
    }

    this.anio.set(valor);
    this.cargar();
  }

  cambiarEjercicio(evento: Event): void {
    this.ejercicioId.set((evento.target as HTMLSelectElement).value);
    this.cargar();
  }

  limpiarFiltros(): void {
    this.periodo.set('mes');
    this.fechaDia.set(fechaIso());
    this.mes.set(fechaIso().slice(0, 7));
    this.anio.set(new Date().getFullYear());
    this.ejercicioId.set('');
    this.cargar();
  }

  formatearDia(clave: string): string {
    if (!clave) {
      return '';
    }

    const texto = this.formatoDia.format(new Date(`${clave.slice(0, 10)}T12:00:00`));
    return texto.charAt(0).toUpperCase() + texto.slice(1);
  }

  formatearMes(clave: string): string {
    if (!clave) {
      return '';
    }

    return this.formatoMes.format(new Date(`${clave.slice(0, 7)}-01T12:00:00`));
  }

  formatearNumero(valor: number): string {
    return this.formatoNumero.format(valor);
  }

  formatearPeso(valor: number): string {
    return `${this.formatearNumero(valor)} kg`;
  }

  formatearDelta(valor: number): string {
    if (!valor) {
      return '=';
    }

    const signo = valor > 0 ? '+' : '';
    return `${signo}${this.formatearNumero(valor)} kg`;
  }

  alturaBarra(valor: number): number {
    return Math.max(4, (valor / this.maxSerie()) * 100);
  }

  claseDelta(valor: number): string {
    if (valor > 0) {
      return 'delta-positivo';
    }

    if (valor < 0) {
      return 'delta-negativo';
    }

    return 'delta-neutro';
  }

  private acortar(texto: string, maximo: number): string {
    return texto.length > maximo ? `${texto.slice(0, maximo - 1)}…` : texto;
  }

  private cargar(): void {
    const solicitud = ++this.solicitud;
    this.cargando.set(true);
    this.error.set(null);

    const rango = this.rango();

    this.service
      .historial({
        ...rango,
        ejercicioId: this.ejercicioId() || undefined,
      })
      .subscribe({
        next: (historial) => {
          if (solicitud !== this.solicitud) {
            return;
          }

          this.historial.set(historial);
          this.cargando.set(false);
        },
        error: (err) => {
          if (solicitud !== this.solicitud) {
            return;
          }

          this.error.set(mensajeDeError(err, 'No se pudo cargar el historial.'));
          this.cargando.set(false);
        },
      });
  }

  private rango(): { desde?: string; hasta?: string } {
    switch (this.periodo()) {
      case 'dia':
        return { desde: this.fechaDia(), hasta: this.fechaDia() };

      case 'mes': {
        const [anio, mes] = this.mes().split('-').map(Number);
        const ultimoDia = new Date(anio, mes, 0).getDate();
        return {
          desde: `${this.mes()}-01`,
          hasta: `${this.mes()}-${String(ultimoDia).padStart(2, '0')}`,
        };
      }

      case 'anio':
        return { desde: `${this.anio()}-01-01`, hasta: `${this.anio()}-12-31` };

      default:
        return {};
    }
  }
}
