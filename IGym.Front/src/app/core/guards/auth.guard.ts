import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.autenticado()) {
    return router.createUrlTree(['/login'], {
      queryParams: { returnUrl: state.url },
    });
  }

  // El panel es para administración y recepción; el kiosco comparte la sesión
  // del login principal y accede a la pantalla de ingreso.
  if (auth.esSocio()) {
    return router.createUrlTree(['/portal']);
  }

  if (auth.esKiosco()) {
    return router.createUrlTree(['/ingreso']);
  }

  return true;
};
