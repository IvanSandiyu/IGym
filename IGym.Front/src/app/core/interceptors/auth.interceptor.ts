import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const token = auth.token();

  const autorizada = token
    ? next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }))
    : next(request);

  return autorizada.pipe(
    catchError((error: HttpErrorResponse) => {
      // Un 401 en el propio login son credenciales incorrectas, no una sesión
      // vencida: no hay que cerrar sesión ni redirigir.
      const esLogin = request.url.endsWith('/auth/login') || request.url.endsWith('/portal/auth/login');

      if (error.status === 401 && auth.autenticado() && !esLogin) {
        auth.logout();
      }

      return throwError(() => error);
    }),
  );
};
