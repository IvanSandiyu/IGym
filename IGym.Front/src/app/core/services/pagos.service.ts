import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Pago, Paginado } from '../models/api.models';

export interface FiltrosPagos {
  socioId?: number;
  desde?: string;
  hasta?: string;
  medioPago?: string;
  pagina?: number;
  tamanoPagina?: number;
}

export interface RegistrarPagoRequest {
  socioId: number;
  medioPago: string;
  planId?: number | null;
  observaciones?: string | null;
}

@Injectable({ providedIn: 'root' })
export class PagosService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/pagos`;

  anular(id: number, motivo?: string | null): Observable<Pago> {
    return this.http.post<Pago>(`${this.url}/${id}/anular`, { motivo: motivo ?? null });
  }

  listar(filtros: FiltrosPagos = {}): Observable<Paginado<Pago>> {
    let params = new HttpParams();
    if (filtros.socioId) params = params.set('socioId', filtros.socioId);
    if (filtros.desde) params = params.set('desde', filtros.desde);
    if (filtros.hasta) params = params.set('hasta', filtros.hasta);
    if (filtros.medioPago) params = params.set('medioPago', filtros.medioPago);
    if (filtros.pagina) params = params.set('pagina', filtros.pagina);
    if (filtros.tamanoPagina) params = params.set('tamanoPagina', filtros.tamanoPagina);

    return this.http.get<Paginado<Pago>>(this.url, { params });
  }

  obtener(id: number): Observable<Pago> {
    return this.http.get<Pago>(`${this.url}/${id}`);
  }

  registrar(datos: RegistrarPagoRequest): Observable<Pago> {
    return this.http.post<Pago>(this.url, datos);
  }
}
