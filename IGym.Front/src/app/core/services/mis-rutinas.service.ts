import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ActualizarEjercicioRequest,
  AgregarEjercicioRequest,
  CrearRutinaRequest,
  EscanearMaquinaResponse,
  HistorialCargas,
  HistorialCargasFiltros,
  Rutina,
  RutinaEjercicio,
} from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class MisRutinasService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/portal/rutinas`;

  listar(): Observable<Rutina[]> {
    return this.http.get<Rutina[]>(this.url);
  }

  historial(filtros: HistorialCargasFiltros = {}): Observable<HistorialCargas> {
    let params = new HttpParams();

    if (filtros.desde) {
      params = params.set('desde', filtros.desde);
    }

    if (filtros.hasta) {
      params = params.set('hasta', filtros.hasta);
    }

    if (filtros.ejercicioId) {
      params = params.set('ejercicioId', filtros.ejercicioId);
    }

    return this.http.get<HistorialCargas>(`${this.url}/historial`, { params });
  }

  crear(datos: CrearRutinaRequest): Observable<Rutina> {
    return this.http.post<Rutina>(this.url, datos);
  }

  renombrar(id: number, datos: CrearRutinaRequest): Observable<Rutina> {
    return this.http.put<Rutina>(`${this.url}/${id}`, datos);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  agregarEjercicio(rutinaId: number, datos: AgregarEjercicioRequest): Observable<Rutina> {
    return this.http.post<Rutina>(`${this.url}/${rutinaId}/ejercicios`, datos);
  }

  actualizarEjercicio(
    rutinaId: number,
    ejercicioId: number,
    datos: ActualizarEjercicioRequest,
  ): Observable<RutinaEjercicio> {
    return this.http.put<RutinaEjercicio>(
      `${this.url}/${rutinaId}/ejercicios/${ejercicioId}`,
      datos,
    );
  }

  eliminarEjercicio(rutinaId: number, ejercicioId: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${rutinaId}/ejercicios/${ejercicioId}`);
  }

  escanearMaquina(imagenBase64: string): Observable<EscanearMaquinaResponse> {
    return this.http.post<EscanearMaquinaResponse>(`${this.url}/escanear`, { imagenBase64 });
  }
}
