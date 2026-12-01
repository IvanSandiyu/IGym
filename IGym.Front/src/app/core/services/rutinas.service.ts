import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, shareReplay, throwError } from 'rxjs';
import { CatalogoRutinas } from '../models/api.models';

/**
 * Carga el catálogo de ejercicios desde `public/rutinas/ejercicios.json`.
 * Es un archivo estático generado con `scripts/generar-rutinas.mjs`, así que
 * no depende de la API ni de una base de datos.
 */
@Injectable({ providedIn: 'root' })
export class RutinasService {
  private readonly http = inject(HttpClient);
  private catalogo$: Observable<CatalogoRutinas> | null = null;

  cargar(): Observable<CatalogoRutinas> {
    if (!this.catalogo$) {
      this.catalogo$ = this.http
        .get<CatalogoRutinas>('rutinas/ejercicios.json')
        .pipe(
          shareReplay({ bufferSize: 1, refCount: false }),
          catchError((error: unknown) => {
            // Si falla, permitimos reintentar en la próxima navegación.
            this.catalogo$ = null;
            return throwError(() => error);
          }),
        );
    }

    return this.catalogo$;
  }
}
