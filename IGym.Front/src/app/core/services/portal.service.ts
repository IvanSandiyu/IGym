import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CambiarPasswordRequest } from '../models/auth.models';
import { SocioPortal } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class PortalService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/portal`;

  perfil(): Observable<SocioPortal> {
    return this.http.get<SocioPortal>(`${this.url}/perfil`);
  }

  cambiarPassword(datos: CambiarPasswordRequest): Observable<void> {
    return this.http.post<void>(`${this.url}/auth/cambiar-password`, datos);
  }
}
