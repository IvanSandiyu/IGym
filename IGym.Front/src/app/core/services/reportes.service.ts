import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Recaudacion, ResumenGeneral } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class ReportesService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/reportes`;

  resumen(): Observable<ResumenGeneral> {
    return this.http.get<ResumenGeneral>(`${this.url}/resumen`);
  }

  recaudacion(desde?: string, hasta?: string): Observable<Recaudacion> {
    let params = new HttpParams();
    if (desde) params = params.set('desde', desde);
    if (hasta) params = params.set('hasta', hasta);

    return this.http.get<Recaudacion>(`${this.url}/recaudacion`, { params });
  }
}
