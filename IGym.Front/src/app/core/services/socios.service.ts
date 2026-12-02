import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Paginado, Socio } from '../models/api.models';

export interface FiltrosSocios {
  buscar?: string;
  soloActivos?: boolean;
  pagina?: number;
  tamanoPagina?: number;
}

export interface CrearSocioRequest {
  documento: string;
  nombre: string;
  apellido: string;
  telefono: string;
  email?: string | null;
  esProfesor?: boolean;
}

export interface ActualizarSocioRequest {
  nombre: string;
  apellido: string;
  telefono: string;
  email?: string | null;
  esProfesor?: boolean | null;
}

@Injectable({ providedIn: 'root' })
export class SociosService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/socios`;

  listar(filtros: FiltrosSocios = {}): Observable<Paginado<Socio>> {
    let params = new HttpParams();
    if (filtros.buscar?.trim()) params = params.set('buscar', filtros.buscar.trim());
    if (filtros.soloActivos) params = params.set('soloActivos', 'true');
    if (filtros.pagina) params = params.set('pagina', filtros.pagina);
    if (filtros.tamanoPagina) params = params.set('tamanoPagina', filtros.tamanoPagina);

    return this.http.get<Paginado<Socio>>(this.url, { params });
  }

  obtener(id: number): Observable<Socio> {
    return this.http.get<Socio>(`${this.url}/${id}`);
  }

  porDni(documento: string): Observable<Socio> {
    return this.http.get<Socio>(`${this.url}/dni/${documento}`);
  }

  crear(datos: CrearSocioRequest): Observable<Socio> {
    return this.http.post<Socio>(this.url, datos);
  }

  actualizar(id: number, datos: ActualizarSocioRequest): Observable<Socio> {
    return this.http.put<Socio>(`${this.url}/${id}`, datos);
  }

  cambiarEstado(id: number, activo: boolean): Observable<void> {
    return this.http.patch<void>(`${this.url}/${id}/estado`, { activo });
  }

  cambiarProfesor(id: number, esProfesor: boolean): Observable<Socio> {
    return this.http.patch<Socio>(`${this.url}/${id}/profesor`, { esProfesor });
  }

  restablecerPassword(id: number): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/restablecer-password`, {});
  }
}
