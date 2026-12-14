import { Component, DestroyRef, inject, signal } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { CheckinsService } from '../../core/services/checkins.service';
import { ResultadoIngreso } from '../../core/models/api.models';
import { mensajeDeError } from '../../core/utils/errores';
import { fechaCorta, fechaHora } from '../../core/utils/formato';

type Estado = 'listo' | 'enviando' | 'bienvenido' | 'rechazado';

@Component({
  selector: 'app-ingreso',
  imports: [],
  templateUrl: './ingreso.html',
  styleUrl: './ingreso.css',
})
export class Ingreso {
  private readonly service = inject(CheckinsService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);

  readonly documento = signal('');
  readonly estado = signal<Estado>('listo');
  readonly respuesta = signal<ResultadoIngreso | null>(null);
  readonly error = signal<string | null>(null);

  readonly teclas = ['1', '2', '3', '4', '5', '6', '7', '8', '9', 'Borrar', '0', 'Aceptar'];
  readonly formatoFecha = fechaCorta;
  readonly formatoFechaHora = fechaHora;

  private temporizador: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    this.destroyRef.onDestroy(() => this.limpiarTemporizador());
  }

  presionar(tecla: string): void {
    if (this.estado() !== 'listo') {
      return;
    }

    this.error.set(null);

    if (tecla === 'Borrar') {
      this.documento.update((valor) => valor.slice(0, -1));
      return;
    }

    if (tecla === 'Aceptar') {
      this.registrar();
      return;
    }

    if (this.documento().length >= 8) {
      return;
    }

    this.documento.update((valor) => valor + tecla);
  }

  registrar(): void {
    if (this.estado() !== 'listo') {
      return;
    }

    const documento = this.documento().trim();
    if (!/^\d{7,8}$/.test(documento)) {
      this.error.set('Ingresá un DNI de 7 u 8 dígitos.');
      return;
    }

    this.limpiarTemporizador();
    this.respuesta.set(null);
    this.error.set(null);
    this.estado.set('enviando');

    this.service.registrar(documento).subscribe({
      next: (respuesta) => {
        this.respuesta.set(respuesta);
        this.documento.set('');
        this.estado.set(respuesta.autorizado ? 'bienvenido' : 'rechazado');
        this.programarReinicio(respuesta.autorizado ? 3000 : 4000);
      },
      error: (err) => {
        this.error.set(mensajeDeError(err, 'No se pudo registrar el ingreso.'));
        this.documento.set('');
        this.estado.set('rechazado');
        this.programarReinicio(4000);
      },
    });
  }

  cerrarSesion(): void {
    this.limpiarTemporizador();
    this.auth.logout();
  }

  private programarReinicio(milisegundos: number): void {
    this.temporizador = setTimeout(() => {
      this.respuesta.set(null);
      this.error.set(null);
      this.estado.set('listo');
      this.temporizador = null;
    }, milisegundos);
  }

  private limpiarTemporizador(): void {
    if (this.temporizador !== null) {
      clearTimeout(this.temporizador);
      this.temporizador = null;
    }
  }
}
