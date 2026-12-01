import { Component, OnDestroy, OnInit, computed, inject, signal, ViewChild, ElementRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CatalogoRutinas, EjercicioRutina, Rutina } from '../../core/models/api.models';
import { MisRutinasService } from '../../core/services/mis-rutinas.service';
import { RutinasService } from '../../core/services/rutinas.service';
import { mensajeDeError } from '../../core/utils/errores';
import { GifPreviewComponent } from '../rutinas/gif-preview';

@Component({
  selector: 'app-escanear-maquina',
  imports: [FormsModule, GifPreviewComponent],
  templateUrl: './escanear-maquina.html',
  styleUrl: './escanear-maquina.css',
})
export class EscanearMaquina implements OnInit, OnDestroy {
  private readonly vision = inject(MisRutinasService);
  private readonly catalogoService = inject(RutinasService);

  @ViewChild('video') private videoRef?: ElementRef<HTMLVideoElement>;
  @ViewChild('canvas') private canvasRef?: ElementRef<HTMLCanvasElement>;

  readonly catalogo = signal<CatalogoRutinas | null>(null);
  readonly rutinas = signal<Rutina[]>([]);

  readonly camaraActiva = signal(false);
  readonly errorCamara = signal<string | null>(null);
  readonly capturando = signal(false);
  readonly analizando = signal(false);
  readonly error = signal<string | null>(null);

  readonly equipoIdentificado = signal<string | null>(null);
  readonly equipoNombre = signal<string | null>(null);
  readonly imagenCapturada = signal<string | null>(null);

  readonly rutinaDestinoId = signal<number | null>(null);
  readonly agregandoId = signal<string | null>(null);
  readonly gifsConError = signal<ReadonlySet<string>>(new Set<string>());

  private stream: MediaStream | null = null;

  readonly ejerciciosFiltrados = computed<EjercicioRutina[]>(() => {
    const catalogo = this.catalogo();
    const equipo = this.equipoIdentificado();

    if (!catalogo || !equipo) {
      return [];
    }

    return catalogo.ejercicios.filter((e) => e.equipo === equipo);
  });

  ngOnInit(): void {
    this.catalogoService.cargar().subscribe({
      next: (catalogo) => this.catalogo.set(catalogo),
      error: (err) =>
        this.error.set(mensajeDeError(err, 'No se pudo cargar el catálogo de ejercicios.')),
    });

    this.vision.listar().subscribe({
      next: (rutinas) => {
        this.rutinas.set(rutinas);
        if (rutinas.length > 0) {
          this.rutinaDestinoId.set(rutinas[0].id);
        }
      },
      error: () => {
        // Las rutinas son opcionales para escanear.
      },
    });
  }

  ngOnDestroy(): void {
    this.detenerCamara();
  }

  async iniciarCamara(): Promise<void> {
    this.errorCamara.set(null);

    if (!navigator.mediaDevices?.getUserMedia) {
      this.errorCamara.set('Tu navegador no soporta acceso a la cámara.');
      return;
    }

    try {
      this.stream = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: 'environment', width: { ideal: 1280 }, height: { ideal: 720 } },
        audio: false,
      });

      const video = this.videoRef?.nativeElement;
      if (video) {
        video.srcObject = this.stream;
        await video.play();
      }

      this.camaraActiva.set(true);
    } catch (err) {
      this.errorCamara.set('No se pudo acceder a la cámara. Verificá los permisos.');
    }
  }

  detenerCamara(): void {
    if (this.stream) {
      this.stream.getTracks().forEach((track) => track.stop());
      this.stream = null;
    }

    const video = this.videoRef?.nativeElement;
    if (video) {
      video.srcObject = null;
    }

    this.camaraActiva.set(false);
  }

  capturar(): void {
    const video = this.videoRef?.nativeElement;
    const canvas = this.canvasRef?.nativeElement;

    if (!video || !canvas) {
      return;
    }

    this.capturando.set(true);

    canvas.width = video.videoWidth || 640;
    canvas.height = video.videoHeight || 480;

    const ctx = canvas.getContext('2d');
    if (!ctx) {
      this.capturando.set(false);
      return;
    }

    ctx.drawImage(video, 0, 0, canvas.width, canvas.height);

    const dataUrl = canvas.toDataURL('image/jpeg', 0.8);
    this.imagenCapturada.set(dataUrl);
    this.detenerCamara();
    this.capturando.set(false);

    this.analizar(dataUrl);
  }

  analizar(imagenBase64: string): void {
    this.analizando.set(true);
    this.error.set(null);
    this.equipoIdentificado.set(null);
    this.equipoNombre.set(null);

    this.vision.escanearMaquina(imagenBase64).subscribe({
      next: (resultado) => {
        this.equipoIdentificado.set(resultado.equipo);
        this.equipoNombre.set(resultado.equipoNombre);
        this.analizando.set(false);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo identificar la máquina.'));
        this.analizando.set(false);
      },
    });
  }

  reintentar(): void {
    this.imagenCapturada.set(null);
    this.equipoIdentificado.set(null);
    this.equipoNombre.set(null);
    this.error.set(null);
    this.iniciarCamara();
  }

  seleccionManual(equipo: string): void {
    const catalogo = this.catalogo();
    const ejercicio = catalogo?.ejercicios.find((e) => e.equipo === equipo);
    const nombre = ejercicio?.equipoNombre ?? equipo;

    this.equipoIdentificado.set(equipo);
    this.equipoNombre.set(nombre);
  }

  agregar(ejercicio: EjercicioRutina): void {
    const rutinaId = this.rutinaDestinoId();

    if (rutinaId === null) {
      this.error.set('Creá una rutina primero para poder agregar ejercicios.');
      return;
    }

    this.agregandoId.set(ejercicio.id);

    this.vision
      .agregarEjercicio(rutinaId, {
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
        next: () => {
          this.agregandoId.set(null);
        },
        error: (err) => {
          this.error.set(mensajeDeError(err, 'No se pudo agregar el ejercicio.'));
          this.agregandoId.set(null);
        },
      });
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

  nombreEquipo(equipo: string): string {
    return this.catalogo()?.ejercicios.find((e) => e.equipo === equipo)?.equipoNombre ?? equipo;
  }

  equiposDisponibles(): string[] {
    const catalogo = this.catalogo();
    if (!catalogo) {
      return [];
    }
    return [...new Set(catalogo.ejercicios.map((e) => e.equipo))].sort();
  }
}
