import { Injectable, NgZone, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { IngresoEvento } from '../models/api.models';
import { AuthService } from './auth.service';

export type EstadoConexion = 'desconectado' | 'conectando' | 'conectado' | 'reconectando';

/**
 * Mantiene la conexión SignalR con la API. El panel se suscribe a ingreso$
 * para refrescar sus listados cuando alguien entra por el kiosco.
 */
@Injectable({ providedIn: 'root' })
export class IngresosRealtimeService {
  private readonly auth = inject(AuthService);
  private readonly zone = inject(NgZone);

  private readonly eventos = new Subject<IngresoEvento>();
  private conexion: HubConnection | null = null;
  private reintento: ReturnType<typeof setTimeout> | null = null;
  private activo = false;

  readonly estado = signal<EstadoConexion>('desconectado');
  readonly ingreso$: Observable<IngresoEvento> = this.eventos.asObservable();

  constructor() {
    this.auth.sesionCerrada.subscribe(() => this.desconectar());
  }

  conectar(): void {
    this.activo = true;

    if (this.conexion || !this.auth.token()) {
      return;
    }

    this.limpiarReintento();
    this.estado.set('conectando');

    const conexion = new HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => this.auth.token() ?? '',
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    conexion.on('ingresoRegistrado', (evento: IngresoEvento) =>
      this.zone.run(() => this.eventos.next(evento)),
    );
    conexion.onreconnecting(() => this.actualizarEstado('reconectando'));
    conexion.onreconnected(() => this.actualizarEstado('conectado'));
    conexion.onclose(() => {
      this.actualizarEstado('desconectado');
      this.conexion = null;

      if (this.activo) {
        this.programarReintento();
      }
    });

    this.conexion = conexion;

    void conexion
      .start()
      .then(() => this.actualizarEstado('conectado'))
      .catch(() => {
        this.actualizarEstado('desconectado');
        this.conexion = null;

        if (this.activo) {
          this.programarReintento();
        }
      });
  }

  desconectar(): void {
    this.activo = false;
    this.limpiarReintento();
    this.estado.set('desconectado');

    const conexion = this.conexion;
    this.conexion = null;

    if (conexion) {
      void conexion.stop();
    }
  }

  private actualizarEstado(estado: EstadoConexion): void {
    this.zone.run(() => this.estado.set(estado));
  }

  private programarReintento(): void {
    this.limpiarReintento();
    this.reintento = setTimeout(() => this.conectar(), 10000);
  }

  private limpiarReintento(): void {
    if (this.reintento !== null) {
      clearTimeout(this.reintento);
      this.reintento = null;
    }
  }
}
