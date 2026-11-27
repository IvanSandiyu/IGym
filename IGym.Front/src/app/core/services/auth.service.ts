import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, UsuarioActual } from '../models/auth.models';

const TOKEN_KEY = 'igym_token';
const USUARIO_KEY = 'igym_usuario';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  readonly usuario = signal<UsuarioActual | null>(this.leerUsuario());

  autenticado(): boolean {
    return !!this.token();
  }

  esAdministrador(): boolean {
    return this.usuario()?.rol === 'Administrador';
  }

  login(datos: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, datos)
      .pipe(tap((respuesta) => this.guardarSesion(respuesta)));
  }

  logout(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(USUARIO_KEY);
    this.usuario.set(null);
    void this.router.navigate(['/login']);
  }

  token(): string | null {
    return sessionStorage.getItem(TOKEN_KEY);
  }

  private guardarSesion(respuesta: LoginResponse): void {
    sessionStorage.setItem(TOKEN_KEY, respuesta.token);
    sessionStorage.setItem(USUARIO_KEY, JSON.stringify(respuesta.usuario));
    this.usuario.set(respuesta.usuario);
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
