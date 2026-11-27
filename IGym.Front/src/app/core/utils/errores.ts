import { HttpErrorResponse } from '@angular/common/http';

export function mensajeDeError(error: unknown, porDefecto = 'Ocurrió un error. Intente nuevamente.'): string {
  const http = error as HttpErrorResponse | null;
  const body = http?.error;

  if (body && typeof body === 'object') {
    const errores = (body as Record<string, unknown>)['errors'];
    if (errores && typeof errores === 'object') {
      const primerGrupo = Object.values(errores as Record<string, unknown>)[0];
      if (Array.isArray(primerGrupo) && typeof primerGrupo[0] === 'string') {
        return primerGrupo[0];
      }
    }

    const titulo = (body as Record<string, unknown>)['title'];
    if (typeof titulo === 'string' && titulo.trim()) {
      return titulo;
    }
  }

  return porDefecto;
}
