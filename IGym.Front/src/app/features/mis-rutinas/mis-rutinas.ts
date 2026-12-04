import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  CatalogoRutinas,
  EjercicioRutina,
  GrupoRutina,
  Rutina,
  RutinaEjercicio,
} from '../../core/models/api.models';
import { MisRutinasService } from '../../core/services/mis-rutinas.service';
import { RutinasService } from '../../core/services/rutinas.service';
import { mensajeDeError } from '../../core/utils/errores';
import { GifPreviewComponent } from '../rutinas/gif-preview';

const POR_PAGINA_PICKER = 60;
const LIMITE_PICKER = 60;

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
  selector: 'app-mis-rutinas',
  imports: [FormsModule, RouterLink, GifPreviewComponent],
  templateUrl: './mis-rutinas.html',
  styleUrl: './mis-rutinas.css',
})
export class MisRutinas implements OnInit {
  private readonly service = inject(MisRutinasService);
  private readonly catalogoService = inject(RutinasService);

  readonly rutinas = signal<Rutina[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);

  readonly nuevoNombre = signal('');
  readonly creando = signal(false);

  readonly seleccionadaId = signal<number | null>(null);
  readonly seleccionada = computed<Rutina | null>(
    () => this.rutinas().find((r) => r.id === this.seleccionadaId()) ?? null,
  );

  readonly renombrandoId = signal<number | null>(null);
  readonly nombreEdicion = signal('');
  readonly guardandoRenombre = signal(false);
  readonly eliminandoRutinaId = signal<number | null>(null);

  readonly agregandoId = signal<string | null>(null);
  readonly gifsConError = signal<ReadonlySet<string>>(new Set<string>());
  readonly guardandoEjercicioId = signal<number | null>(null);
  readonly eliminandoEjercicioId = signal<number | null>(null);

  // Catálogo para el picker.
  readonly catalogo = signal<CatalogoRutinas | null>(null);
  readonly pickerAbierto = signal(false);
  readonly pickerGrupo = signal<string>('pecho');
  readonly pickerMusculo = signal('');
  readonly pickerBusqueda = signal('');
  readonly pickerLimite = signal(LIMITE_PICKER);

  readonly grupos = computed<GrupoRutina[]>(() => this.catalogo()?.grupos ?? []);

  readonly grupoPickerActual = computed<GrupoRutina | null>(
    () => this.grupos().find((g) => g.id === this.pickerGrupo()) ?? null,
  );

  readonly musculosPicker = computed<OpcionFiltro[]>(() => {
    const grupo = this.pickerGrupo();
    const valores = new Map<string, string>();

    for (const ejercicio of this.catalogo()?.ejercicios ?? []) {
      if (ejercicio.grupo === grupo) {
        valores.set(ejercicio.musculo, ejercicio.musculoNombre);
      }
    }

    return [...valores.entries()]
      .map(([valor, nombre]) => ({ valor, nombre }))
      .sort((a, b) => a.nombre.localeCompare(b.nombre, 'es'));
  });

  readonly ejerciciosPicker = computed<EjercicioRutina[]>(() => {
    const catalogo = this.catalogo();
    if (!catalogo) {
      return [];
    }

    const grupo = this.pickerGrupo();
    const musculo = this.pickerMusculo();
    const texto = normalizar(this.pickerBusqueda());

    return catalogo.ejercicios.filter((ejercicio) => {
      if (ejercicio.grupo !== grupo) {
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

  readonly ejerciciosPickerVisibles = computed<EjercicioRutina[]>(() =>
    this.ejerciciosPicker().slice(0, this.pickerLimite()),
  );

  readonly idsAgregados = computed<ReadonlySet<string>>(() => {
    const seleccionada = this.seleccionada();
    if (!seleccionada) {
      return new Set<string>();
    }

    return new Set(seleccionada.ejercicios.map((e) => e.ejercicioId));
  });

  ngOnInit(): void {
    this.cargarRutinas();
    this.catalogoService.cargar().subscribe({
      next: (catalogo) => this.catalogo.set(catalogo),
      error: () => {
        // El picker no podrá usarse, pero las rutinas existentes sí.
      },
    });
  }

  cargarRutinas(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.service.listar().subscribe({
      next: (rutinas) => {
        this.rutinas.set(rutinas);

        if (rutinas.length > 0 && this.seleccionadaId() === null) {
          this.seleccionadaId.set(rutinas[0].id);
        }

        this.cargando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudieron cargar tus rutinas.'));
        this.cargando.set(false);
      },
    });
  }

  crearRutina(): void {
    const nombre = this.nuevoNombre().trim();

    if (!nombre) {
      return;
    }

    this.creando.set(true);
    this.error.set(null);

    this.service.crear({ nombre }).subscribe({
      next: (rutina) => {
        this.rutinas.update((actuales) => [...actuales, rutina]);
        this.seleccionadaId.set(rutina.id);
        this.nuevoNombre.set('');
        this.creando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo crear la rutina.'));
        this.creando.set(false);
      },
    });
  }

  seleccionar(id: number): void {
    this.seleccionadaId.set(id);
  }

  empezarRenombre(rutina: Rutina, evento: Event): void {
    evento.stopPropagation();
    this.renombrandoId.set(rutina.id);
    this.nombreEdicion.set(rutina.nombre);
  }

  cancelarRenombre(): void {
    this.renombrandoId.set(null);
    this.nombreEdicion.set('');
  }

  guardarRenombre(rutina: Rutina): void {
    const nombre = this.nombreEdicion().trim();

    if (!nombre || nombre === rutina.nombre) {
      this.cancelarRenombre();
      return;
    }

    this.guardandoRenombre.set(true);

    this.service.renombrar(rutina.id, { nombre }).subscribe({
      next: (actualizada) => {
        this.reemplazarRutina(actualizada);
        this.guardandoRenombre.set(false);
        this.cancelarRenombre();
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo renombrar la rutina.'));
        this.guardandoRenombre.set(false);
      },
    });
  }

  eliminarRutina(rutina: Rutina, evento: Event): void {
    evento.stopPropagation();

    if (!window.confirm(`¿Eliminar la rutina "${rutina.nombre}"?`)) {
      return;
    }

    this.eliminandoRutinaId.set(rutina.id);

    this.service.eliminar(rutina.id).subscribe({
      next: () => {
        this.rutinas.update((actuales) => actuales.filter((r) => r.id !== rutina.id));

        if (this.seleccionadaId() === rutina.id) {
          const restantes = this.rutinas();
          this.seleccionadaId.set(restantes.length > 0 ? restantes[0].id : null);
        }

        this.eliminandoRutinaId.set(null);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo eliminar la rutina.'));
        this.eliminandoRutinaId.set(null);
      },
    });
  }

  abrirPicker(): void {
    this.pickerGrupo.set(this.grupos()[0]?.id ?? 'pecho');
    this.pickerMusculo.set('');
    this.pickerBusqueda.set('');
    this.pickerLimite.set(LIMITE_PICKER);
    this.pickerAbierto.set(true);
  }

  cerrarPicker(): void {
    this.pickerAbierto.set(false);
  }

  cambiarGrupo(valor: string): void {
    this.pickerGrupo.set(valor);
    this.pickerMusculo.set('');
    this.pickerLimite.set(LIMITE_PICKER);
  }

  mostrarMasPicker(): void {
    this.pickerLimite.update((valor) => valor + POR_PAGINA_PICKER);
  }

  gifConError(id: string | number): boolean {
    return this.gifsConError().has(String(id));
  }

  marcarGifError(id: string | number): void {
    const clave = String(id);
    const actuales = this.gifsConError();

    if (actuales.has(clave)) {
      return;
    }

    const nuevos = new Set(actuales);
    nuevos.add(clave);
    this.gifsConError.set(nuevos);
  }

  yaAgregado(ejercicioId: string): boolean {
    return this.idsAgregados().has(ejercicioId);
  }

  agregar(ejercicio: EjercicioRutina): void {
    const rutina = this.seleccionada();

    if (!rutina) {
      return;
    }

    this.agregandoId.set(ejercicio.id);

    this.service
      .agregarEjercicio(rutina.id, {
        ejercicioId: ejercicio.id,
        nombre: ejercicio.nombre,
        grupo: ejercicio.grupo,
        musculo: ejercicio.musculo,
        equipo: ejercicio.equipo,
        gifUrl: ejercicio.gifUrl,
        peso: 0,
        repeticiones: 0,
      })
      .subscribe({
        next: (actualizada) => {
          this.reemplazarRutina(actualizada);
          this.agregandoId.set(null);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo agregar el ejercicio.'));
          this.agregandoId.set(null);
        },
      });
  }

  actualizarCarga(
    rutina: Rutina,
    ejercicio: RutinaEjercicio,
    campo: 'peso' | 'repeticiones',
    evento: Event,
  ): void {
    const valor = Number((evento.target as HTMLInputElement).value);

    if (Number.isNaN(valor)) {
      return;
    }

    const peso = campo === 'peso' ? valor : ejercicio.peso;
    const repeticiones = campo === 'repeticiones' ? valor : ejercicio.repeticiones;

    if (peso === ejercicio.peso && repeticiones === ejercicio.repeticiones) {
      return;
    }

    this.guardandoEjercicioId.set(ejercicio.id);

    this.service
      .actualizarEjercicio(rutina.id, ejercicio.id, { peso, repeticiones })
      .subscribe({
        next: (actualizado) => {
          this.rutinas.update((actuales) =>
            actuales.map((r) => {
              if (r.id !== rutina.id) {
                return r;
              }

              return {
                ...r,
                ejercicios: r.ejercicios.map((e) =>
                  e.id === actualizado.id ? actualizado : e,
                ),
              };
            }),
          );
          this.guardandoEjercicioId.set(null);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo guardar la carga.'));
          this.guardandoEjercicioId.set(null);
        },
      });
  }

  quitarEjercicio(rutina: Rutina, ejercicio: RutinaEjercicio): void {
    this.eliminandoEjercicioId.set(ejercicio.id);

    this.service.eliminarEjercicio(rutina.id, ejercicio.id).subscribe({
      next: () => {
        this.rutinas.update((actuales) =>
          actuales.map((r) => {
            if (r.id !== rutina.id) {
              return r;
            }

            return {
              ...r,
              totalEjercicios: r.totalEjercicios - 1,
              ejercicios: r.ejercicios.filter((e) => e.id !== ejercicio.id),
            };
          }),
        );
        this.eliminandoEjercicioId.set(null);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo quitar el ejercicio.'));
        this.eliminandoEjercicioId.set(null);
      },
    });
  }

  private reemplazarRutina(actualizada: Rutina): void {
    this.rutinas.update((actuales) =>
      actuales.map((r) => (r.id === actualizada.id ? actualizada : r)),
    );
  }
}
