import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Membresia, Paginado, Plan } from '../models/api.models';

export interface FiltrosMembresias {
  socioId?: number;
  estado?: string;
  vigentes?: boolean;
  pagina?: number;
  tamanoPagina?: number;
}

@Injectable({ providedIn: 'root' })
export class CatalogosService {
  private readonly http = inject(HttpClient);

  listarPlanes(soloActivos = true): Observable<Plan[]> {
    return this.http.get<Plan[]>(`${environment.apiUrl}/planes`, {
      params: new HttpParams().set('soloActivos', soloActivos),
    });
  }

  actualizarPlan(
    id: number,
    datos: { nombre: string; precio: number; duracionDias: number; activo: boolean },
  ): Observable<Plan> {
    return this.http.put<Plan>(`${environment.apiUrl}/planes/${id}`, datos);
  }

  listarMembresias(filtros: FiltrosMembresias = {}): Observable<Paginado<Membresia>> {
    let params = new HttpParams();
    if (filtros.socioId) params = params.set('socioId', filtros.socioId);
    if (filtros.estado) params = params.set('estado', filtros.estado);
    if (filtros.vigentes !== undefined) params = params.set('vigentes', filtros.vigentes);
    if (filtros.pagina) params = params.set('pagina', filtros.pagina);
    if (filtros.tamanoPagina) params = params.set('tamanoPagina', filtros.tamanoPagina);

    return this.http.get<Paginado<Membresia>>(`${environment.apiUrl}/membresias`, { params });
  }

  obtenerMembresia(id: number): Observable<Membresia> {
    return this.http.get<Membresia>(`${environment.apiUrl}/membresias/${id}`);
  }
}
