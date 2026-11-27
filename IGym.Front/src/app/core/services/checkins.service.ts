import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Ingreso, Paginado, ResultadoIngreso } from '../models/api.models';

export interface FiltrosIngresos {
  fecha?: string;
  socioId?: number;
  soloAutorizados?: boolean | null;
  pagina?: number;
  tamanoPagina?: number;
}

@Injectable({ providedIn: 'root' })
export class CheckinsService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/checkins`;

  registrar(documento: string): Observable<ResultadoIngreso> {
    return this.http.post<ResultadoIngreso>(this.url, { documento });
  }

  listar(filtros: FiltrosIngresos = {}): Observable<Paginado<Ingreso>> {
    let params = new HttpParams();
    if (filtros.fecha) params = params.set('fecha', filtros.fecha);
    if (filtros.socioId) params = params.set('socioId', filtros.socioId);
    if (filtros.soloAutorizados !== null && filtros.soloAutorizados !== undefined) {
      params = params.set('soloAutorizados', filtros.soloAutorizados);
    }
    if (filtros.pagina) params = params.set('pagina', filtros.pagina);
    if (filtros.tamanoPagina) params = params.set('tamanoPagina', filtros.tamanoPagina);

    return this.http.get<Paginado<Ingreso>>(this.url, { params });
  }
}
