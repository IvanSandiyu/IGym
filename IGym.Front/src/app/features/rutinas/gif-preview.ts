import {
  AfterViewInit,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnDestroy,
  Output,
  ViewChild,
  signal,
} from '@angular/core';

/**
 * Muestra el primer cuadro del GIF como vista previa estática y sólo reproduce
 * la animación mientras el puntero está encima (o el elemento tiene foco).
 *
 * El GIF se dibuja en un canvas para que no consuma CPU mientras está quieto.
 * La carga de la vista previa se difiere hasta que la tarjeta entra en pantalla.
 */
@Component({
  selector: 'app-gif-preview',
  template: `
    <canvas #lienzo class="gif-preview" [class.oculto]="activo() || !listo()"></canvas>
    @if (!listo()) {
      <span class="gif-cargando" [class.oculto]="activo()">…</span>
    }
    <img
      class="gif-preview"
      [class.oculto]="!activo()"
      [attr.src]="activo() ? src : null"
      [alt]="alt"
      (error)="fallo.emit()"
    />
  `,
  styles: [
    `
      :host {
        display: block;
        position: relative;
        width: 100%;
        height: 100%;
        cursor: zoom-in;
      }

      :host:focus-visible {
        outline: 2px solid var(--primary);
        outline-offset: -2px;
      }

      .gif-preview {
        position: absolute;
        inset: 0;
        width: 100%;
        height: 100%;
        object-fit: contain;
      }

      .oculto {
        visibility: hidden;
      }

      .gif-cargando {
        position: absolute;
        inset: 0;
        display: grid;
        place-items: center;
        color: var(--muted);
        font-size: 22px;
        letter-spacing: 0.1em;
      }
    `,
  ],
  host: {
    '(mouseenter)': 'activar()',
    '(mouseleave)': 'desactivar()',
    '(focus)': 'activar()',
    '(blur)': 'desactivar()',
    tabindex: '0',
    role: 'img',
    '[attr.aria-label]': 'alt',
  },
})
export class GifPreviewComponent implements AfterViewInit, OnDestroy {
  @Input({ required: true }) src = '';

  @Input() alt = '';

  @Output() fallo = new EventEmitter<void>();

  @ViewChild('lienzo') private lienzo?: ElementRef<HTMLCanvasElement>;

  readonly activo = signal(false);
  readonly listo = signal(false);

  private observador?: IntersectionObserver;
  private imagen?: HTMLImageElement;

  ngAfterViewInit(): void {
    const canvas = this.lienzo?.nativeElement;

    if (!canvas || typeof IntersectionObserver === 'undefined') {
      this.cargarVistaPrevia();
      return;
    }

    this.observador = new IntersectionObserver(
      (entradas) => {
        if (!entradas.some((entrada) => entrada.isIntersecting)) {
          return;
        }

        this.observador?.disconnect();
        this.observador = undefined;
        this.cargarVistaPrevia();
      },
      { rootMargin: '200px' },
    );

    this.observador.observe(canvas);
  }

  ngOnDestroy(): void {
    this.observador?.disconnect();
    this.liberarImagen();
  }

  activar(): void {
    this.activo.set(true);
  }

  desactivar(): void {
    this.activo.set(false);
  }

  private cargarVistaPrevia(): void {
    if (this.listo() || this.imagen || !this.src) {
      return;
    }

    const imagen = new Image();
    this.imagen = imagen;

    imagen.onload = () => {
      const canvas = this.lienzo?.nativeElement;

      if (canvas) {
        canvas.width = imagen.naturalWidth || 1;
        canvas.height = imagen.naturalHeight || 1;
        canvas.getContext('2d')?.drawImage(imagen, 0, 0);
        this.listo.set(true);
      }

      // El cuadro ya está en el canvas: soltamos el GIF animado para que no
      // siga consumiendo recursos mientras está quieto.
      this.liberarImagen();
    };

    imagen.onerror = () => {
      this.liberarImagen();
      this.fallo.emit();
    };

    imagen.src = this.src;
  }

  private liberarImagen(): void {
    if (!this.imagen) {
      return;
    }

    this.imagen.onload = null;
    this.imagen.onerror = null;
    this.imagen.src = '';
    this.imagen = undefined;
  }
}
