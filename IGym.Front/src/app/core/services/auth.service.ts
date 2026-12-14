import { HttpClient } from '@angular/common/http';
import { inject, Injectable, NgZone, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, Subject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, LoginSocioRequest, UsuarioActual } from '../models/auth.models';

const TOKEN_KEY = 'igym_token';
const USUARIO_KEY = 'igym_usuario';
const CANAL_SESION = 'igym-sesion';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly zone = inject(NgZone);

  readonly usuario = signal<UsuarioActual | null>(this.leerUsuario());

  /** Avisa a los servicios conectados (por ejemplo, SignalR) que la sesión terminó. */
  readonly sesionCerrada = new Subject<void>();

  /**
   * Cada ventana tiene su propia copia del sessionStorage, pero el canal es
   * del mismo origen. Así, cuando cualquier ventana cierra sesión, las demás
   * (por ejemplo, la del kiosco abierta desde el panel) también quedan sin
   * sesión aunque tuvieran una copia del token.
   */
  private readonly canalSesion =
    typeof BroadcastChannel !== 'undefined' ? new BroadcastChannel(CANAL_SESION) : null;

  constructor() {
    this.canalSesion?.addEventListener('message', (evento: MessageEvent) => {
      const mensaje = evento.data as { tipo?: string; rol?: string } | string;

      if (typeof mensaje === 'string') {
        if (mensaje !== 'logout') {
          return;
        }
      } else if (mensaje?.tipo !== 'logout') {
        return;
      }

      const rolMensaje = typeof mensaje === 'string' ? undefined : mensaje.rol;
      const rolActual = this.usuario()?.rol;

      // No cerramos la sesión de otro tipo de usuario (por ejemplo, el panel
      // de administración cuando el que cerró sesión fue un socio).
      if (rolMensaje && rolActual && rolMensaje !== rolActual) {
        return;
      }

      this.zone.run(() => {
        const teniaSesion = this.autenticado();
        const destino = this.router.url;
        this.limpiarSesion();
        this.sesionCerrada.next();

        if (teniaSesion) {
          this.irAlLogin(destino);
        }
      });
    });
  }

  autenticado(): boolean {
    return !!this.token();
  }

  esAdministrador(): boolean {
    return this.usuario()?.rol === 'Administrador';
  }

  esSocio(): boolean {
    return this.usuario()?.rol === 'Socio';
  }

  esKiosco(): boolean {
    return this.usuario()?.rol === 'Kiosco';
  }

  debeCambiarPassword(): boolean {
    return this.usuario()?.debeCambiarPassword === true;
  }

  login(datos: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, datos)
      .pipe(tap((respuesta) => this.guardarSesion(respuesta)));
  }

  loginSocio(datos: LoginSocioRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/portal/auth/login`, datos)
      .pipe(tap((respuesta) => this.guardarSesion(respuesta)));
  }

  /** Marca la contraseña como cambiada sin obligar a volver a iniciar sesión. */
  marcarPasswordCambiada(): void {
    const actual = this.usuario();

    if (!actual) {
      return;
    }

    const actualizado: UsuarioActual = { ...actual, debeCambiarPassword: false };
    sessionStorage.setItem(USUARIO_KEY, JSON.stringify(actualizado));
    this.usuario.set(actualizado);
  }

  logout(): void {
    const destino = this.router.url;
    const rol = this.usuario()?.rol;

    this.limpiarSesion();
    this.canalSesion?.postMessage({ tipo: 'logout', rol });
    this.sesionCerrada.next();
    this.irAlLogin(destino);
  }

  token(): string | null {
    return sessionStorage.getItem(TOKEN_KEY);
  }

  private guardarSesion(respuesta: LoginResponse): void {
    sessionStorage.setItem(TOKEN_KEY, respuesta.token);
    sessionStorage.setItem(USUARIO_KEY, JSON.stringify(respuesta.usuario));
    this.usuario.set(respuesta.usuario);
  }

  private limpiarSesion(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(USUARIO_KEY);
    this.usuario.set(null);
  }

  private irAlLogin(destino: string): void {
    const esPortal = destino.startsWith('/portal');
    const login = esPortal ? '/portal/login' : '/login';
    const inicio = esPortal ? '/portal' : '/admin';
    const returnUrl = destino.startsWith(login) ? inicio : destino;

    void this.router.navigate([login], { queryParams: { returnUrl } });
  }

  private leerUsuario(): UsuarioActual | null {
    const crudo = sessionStorage.getItem(USUARIO_KEY);
    if (!crudo) {
      return null;
    }

    try {
      return JSON.parse(crudo) as UsuarioActual;
    } catch {
      sessionStorage.removeItem(USUARIO_KEY);
      return null;
    }
  }
}
