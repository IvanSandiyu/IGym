import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CatalogoRutinas, EjercicioRutina, GrupoRutina } from '../../core/models/api.models';
import { AuthService } from '../../core/services/auth.service';
import { RutinasService } from '../../core/services/rutinas.service';
import { mensajeDeError } from '../../core/utils/errores';
import { GifPreviewComponent } from './gif-preview';

const POR_PAGINA = 24;

function normalizar(valor: string): string {
  return valor
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .trim();
}

interface OpcionFiltro {
  valor: string;
  nombre: string;
}

@Component({
  selector: 'app-rutinas',
  imports: [FormsModule, RouterLink, GifPreviewComponent],
  templateUrl: './rutinas.html',
  styleUrl: './rutinas.css',
})
export class Rutinas implements OnInit {
  private readonly service = inject(RutinasService);
  readonly auth = inject(AuthService);

  readonly catalogo = signal<CatalogoRutinas | null>(null);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);

  readonly grupoId = signal<string | null>(null);
  readonly busqueda = signal('');
  readonly equipo = signal('');
  readonly musculo = signal('');
  readonly pagina = signal(1);
  readonly gifsConError = signal<ReadonlySet<string>>(new Set<string>());

  readonly grupos = computed<GrupoRutina[]>(() => this.catalogo()?.grupos ?? []);

  readonly grupoActual = computed<GrupoRutina | null>(
    () => this.grupos().find((grupo) => grupo.id === this.grupoId()) ?? null,
  );

  readonly totalPorGrupo = computed<ReadonlyMap<string, number>>(() => {
    const totales = new Map<string, number>();

    for (const ejercicio of this.catalogo()?.ejercicios ?? []) {
      totales.set(ejercicio.grupo, (totales.get(ejercicio.grupo) ?? 0) + 1);
    }

    return totales;
  });

  readonly ejerciciosFiltrados = computed<EjercicioRutina[]>(() => {
    const grupo = this.grupoId();

    if (!grupo) {
      return [];
    }

    const texto = normalizar(this.busqueda());
    const equipo = this.equipo();
    const musculo = this.musculo();

    return (this.catalogo()?.ejercicios ?? []).filter((ejercicio) => {
      if (ejercicio.grupo !== grupo) {
        return false;
      }

      if (equipo && ejercicio.equipo !== equipo) {
        return false;
      }

      if (musculo && ejercicio.musculo !== musculo) {
        return false;
      }

      if (!texto) {
        return true;
      }

      const contenido = normalizar(
        `${ejercicio.nombre} ${ejercicio.musculoNombre} ${ejercicio.equipoNombre}`,
      );

      return contenido.includes(texto);
    });
  });

  readonly equipos = computed<OpcionFiltro[]>(() => this.opciones('equipo', 'equipoNombre'));

  readonly musculos = computed<OpcionFiltro[]>(() => this.opciones('musculo', 'musculoNombre'));

  readonly totalPaginas = computed(() =>
    Math.max(1, Math.ceil(this.ejerciciosFiltrados().length / POR_PAGINA)),
  );

  readonly paginaActual = computed(() => Math.min(this.pagina(), this.totalPaginas()));

  readonly ejerciciosPagina = computed<EjercicioRutina[]>(() => {
    const inicio = (this.paginaActual() - 1) * POR_PAGINA;
    return this.ejerciciosFiltrados().slice(inicio, inicio + POR_PAGINA);
  });

  ngOnInit(): void {
    this.service.cargar().subscribe({
      next: (catalogo) => {
        this.catalogo.set(catalogo);
        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(
          mensajeDeError(err, 'No se pudo cargar el catálogo de ejercicios.'),
        );
        this.cargando.set(false);
      },
    });
  }

  seleccionarGrupo(id: string): void {
    this.grupoId.set(id);
    this.busqueda.set('');
    this.equipo.set('');
    this.musculo.set('');
    this.pagina.set(1);
    this.gifsConError.set(new Set<string>());
  }

  volverAGrupos(): void {
    this.grupoId.set(null);
    this.busqueda.set('');
    this.equipo.set('');
    this.musculo.set('');
    this.pagina.set(1);
  }

  buscar(valor: string): void {
    this.busqueda.set(valor);
    this.pagina.set(1);
  }

  filtrarEquipo(valor: string): void {
    this.equipo.set(valor);
    this.pagina.set(1);
  }

  filtrarMusculo(valor: string): void {
    this.musculo.set(valor);
    this.pagina.set(1);
  }

  limpiarFiltros(): void {
    this.busqueda.set('');
    this.equipo.set('');
    this.musculo.set('');
    this.pagina.set(1);
  }

  cambiarPagina(nueva: number): void {
    if (nueva < 1 || nueva > this.totalPaginas()) {
      return;
    }

    this.pagina.set(nueva);
  }

  totalGrupo(id: string): number {
    return this.totalPorGrupo().get(id) ?? 0;
  }

  gifConError(id: string): boolean {
    return this.gifsConError().has(id);
  }

  marcarGifError(id: string): void {
    const actuales = this.gifsConError();

    if (actuales.has(id)) {
      return;
    }

    const nuevos = new Set(actuales);
    nuevos.add(id);
    this.gifsConError.set(nuevos);
  }

  private opciones(
    campo: 'equipo' | 'musculo',
    etiqueta: 'equipoNombre' | 'musculoNombre',
  ): OpcionFiltro[] {
    const grupo = this.grupoId();
    const valores = new Map<string, string>();

    for (const ejercicio of this.catalogo()?.ejercicios ?? []) {
      if (ejercicio.grupo === grupo) {
        valores.set(ejercicio[campo], ejercicio[etiqueta]);
      }
    }

    return [...valores.entries()]
      .map(([valor, nombre]) => ({ valor, nombre }))
      .sort((a, b) => a.nombre.localeCompare(b.nombre, 'es'));
  }
}
